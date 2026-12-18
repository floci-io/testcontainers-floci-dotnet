using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Floci.Testcontainers.Core;

/// <summary>Which control-plane paths a container's image answers on.</summary>
internal enum ControlPlaneMode
{
    /// <summary>Not known yet: the contract paths are tried first.</summary>
    Unknown,

    /// <summary>The image serves the <c>/_floci</c> contract.</summary>
    Contract,

    /// <summary>The image predates the contract: <see cref="CloudDescriptor.LegacyPaths" /> are used.</summary>
    Legacy,
}

/// <summary>A container that keeps the control-plane state of its emulator.</summary>
internal interface IFlociControlPlaneContainer
{
    /// <summary>Gets the container's control plane.</summary>
    FlociControlPlane ControlPlane { get; }
}

/// <summary>
/// One emulator's control plane: calls the <c>/_floci</c> contract first
/// and, once a contract path answers 404, switches to the cloud's legacy paths for the rest of the
/// container's life.
/// </summary>
/// <remarks>
/// <para>
/// The decision is made once, by the first answer that can tell the two kinds of image apart. A 404
/// on a contract path whose legacy path is different marks the image as legacy; any other answer on
/// such a path marks it as contract. An answer on a path the two share decides nothing: floci-az
/// served <c>/_floci/health</c> long before the contract, so only its reset tells: a 404 on the
/// contract reset is retried on <c>/_admin/reset</c>, and the image is legacy only if that path answers
/// something other than 404.
/// </para>
/// <para>
/// The TLS certificate is the exception: a contract image answers 404 on <c>/_floci/tls-cert</c> while
/// TLS is off, so that 404 decides nothing. While the image is still undecided it is followed by one
/// request to the legacy path (floci/floci's <c>/_floci/ca.pem</c>); when that path answers something
/// other than 404 it is kept for the certificate for the container's life.
/// </para>
/// <para>
/// A 503 on <c>/_floci/health</c> is the contract's <c>DOWN</c> only with a JSON <c>status</c> of
/// <c>UP</c> or <c>DOWN</c>. Any other 503 (an older floci-gcp with GCS off answers a Google error
/// there) settles nothing, so the legacy health path is asked: any answer but 404 means legacy.
/// </para>
/// <para>Everything here can go, in one place, once the oldest supported image serves the contract.</para>
/// </remarks>
internal sealed class FlociControlPlane
{
    // HttpClient's default 100 s timeout: a state reset that tears down sibling containers can be slow.
    // Readiness probes pass their own short-timeout client.
    private static readonly HttpClient DefaultHttp = new();

    private readonly HttpClient _http;

    private int _mode;

    private volatile bool _legacyTlsCert;

    private volatile string? _readinessInitPath;

    private volatile bool _healthConfirmsNoInit;

    /// <summary>Initializes a new instance of the <see cref="FlociControlPlane" /> class.</summary>
    /// <param name="cloud">The emulator's descriptor.</param>
    /// <param name="http">The client to send requests with; a shared one by default.</param>
    public FlociControlPlane(CloudDescriptor cloud, HttpClient? http = null)
    {
        Cloud = cloud;
        _http = http ?? DefaultHttp;
    }

    /// <summary>Gets the emulator's descriptor.</summary>
    public CloudDescriptor Cloud { get; }

    /// <summary>Gets which paths the image answers on, as far as known.</summary>
    public ControlPlaneMode Mode => (ControlPlaneMode)Volatile.Read(ref _mode);

    /// <summary>Gets the paths in use: the legacy ones once the image is known to predate the contract.</summary>
    public ControlPlanePaths Paths => Mode == ControlPlaneMode.Legacy ? Cloud.LegacyPaths : Cloud.ContractPaths;

    /// <summary>
    /// Sends one readiness probe to <c>/_floci/health</c>, or to the legacy health path once the image
    /// is known to be legacy. A 404 on the contract path switches to the legacy one. A 200 means ready;
    /// a 503 <c>DOWN</c>, a 401 (OCI signature enforcement), any other answer and a connection error
    /// mean not ready yet.
    /// </summary>
    /// <param name="baseUrl">The emulator's base URL, e.g. <c>http://localhost:32781</c>.</param>
    /// <param name="http">The client to probe with, e.g. one that accepts any certificate; this control plane's own by default.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns><see langword="true" /> once the emulator reports itself ready.</returns>
    /// <exception cref="InvalidOperationException">The health answer names another cloud.</exception>
    public async Task<bool> ProbeHealthAsync(string baseUrl, HttpClient? http = null, CancellationToken ct = default)
    {
        var legacy = Mode == ControlPlaneMode.Legacy;
        var path = legacy ? Cloud.LegacyPaths.Health : Cloud.ContractPaths.Health;
        HttpResponseMessage response;
        try
        {
            response = await (http ?? _http).GetAsync(Url(baseUrl, path), ct).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is TaskCanceledException && !ct.IsCancellationRequested))
        {
            // Not listening yet: says nothing about the image.
            return false;
        }

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                if (!legacy)
                {
                    Observe(path, Cloud.LegacyPaths.Health, response.StatusCode);
                }

                return false;
            }

            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!legacy && Mode == ControlPlaneMode.Unknown && IsForeignUnavailable(response.StatusCode, body))
            {
                // Not a Floci DOWN: an older image routing the path elsewhere (floci-gcp with GCS off
                // answers a Google error). The legacy health path settles it.
                return await ProbeLegacyHealthAsync(baseUrl, http ?? _http, ct).ConfigureAwait(false);
            }

            if (!legacy)
            {
                Observe(path, Cloud.LegacyPaths.Health, response.StatusCode);
            }

            CheckCloud(body);
            _healthConfirmsNoInit = IsPreContractAzureHealth(body);
            return response.StatusCode == HttpStatusCode.OK;
        }
    }

    /// <summary>Checks health, then waits for completed startup hooks when the image serves init.</summary>
    /// <param name="baseUrl">The emulator endpoint.</param>
    /// <param name="http">The short-timeout readiness client.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Whether health and init readiness both succeeded.</returns>
    public async Task<bool> ProbeReadyAsync(string baseUrl, HttpClient? http = null, CancellationToken ct = default)
    {
        if (!await ProbeHealthAsync(baseUrl, http, ct).ConfigureAwait(false))
        {
            return false;
        }

        var selected = _readinessInitPath;
        var path = selected ?? Paths.Init;
        if (string.IsNullOrEmpty(path))
        {
            return true;
        }

        try
        {
            using var response = await (http ?? _http).GetAsync(Url(baseUrl, path!), ct).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                // Azure shared this health path before init existed. A missing route alone
                // cannot distinguish an old image from a temporarily unavailable contract route.
                if (selected is null && Mode == ControlPlaneMode.Unknown && _healthConfirmsNoInit)
                {
                    return true;
                }

                return false;
            }

            _readinessInitPath = path;
            if (response.StatusCode != HttpStatusCode.OK)
            {
                return false;
            }

            using var answer = JsonDocument.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
            return answer.RootElement.ValueKind == JsonValueKind.Object
                && answer.RootElement.TryGetProperty("completed", out var completed)
                && completed.ValueKind == JsonValueKind.Object
                && completed.TryGetProperty("ready", out var ready)
                && ready.ValueKind == JsonValueKind.True;
        }
        catch (JsonException)
        {
            return false;
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is TaskCanceledException && !ct.IsCancellationRequested))
        {
            return false;
        }
    }

    /// <summary>
    /// Wipes all emulator state. Any 2xx answer is success: the contract answers 200 and floci-az's
    /// legacy <c>/_admin/reset</c> answers 204.
    /// </summary>
    /// <param name="baseUrl">The emulator's base URL.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes once the state is reset.</returns>
    /// <exception cref="NotSupportedException">The image has no state reset.</exception>
    /// <exception cref="InvalidOperationException">The emulator did not answer with a 2xx.</exception>
    public async Task ResetAsync(string baseUrl, CancellationToken ct = default)
    {
        await DecideByHealthAsync(baseUrl, ct).ConfigureAwait(false);
        var contract = Cloud.ContractPaths.Reset!;
        var legacy = Cloud.LegacyPaths.Reset;

        if (Mode != ControlPlaneMode.Legacy)
        {
            using var response = await PostAsync(baseUrl, contract, ct).ConfigureAwait(false);
            if (response.StatusCode != HttpStatusCode.NotFound)
            {
                Observe(contract, legacy, response.StatusCode);
                if (!response.IsSuccessStatusCode)
                {
                    throw ResetFailed(response.StatusCode, contract);
                }

                return;
            }

            // Per path: an undecided image (floci-az before 0.18.0 serves /_floci/health but not this)
            // tries the legacy path, and is legacy only if that path is there.
            if (Mode == ControlPlaneMode.Contract || legacy == contract)
            {
                throw ResetFailed(response.StatusCode, contract);
            }

            if (legacy is null)
            {
                throw NoReset(contract);
            }

            using var retry = await PostAsync(baseUrl, legacy, ct).ConfigureAwait(false);
            if (retry.StatusCode == HttpStatusCode.NotFound)
            {
                throw ResetFailed(response.StatusCode, contract);
            }

            Decide(ControlPlaneMode.Legacy);
            if (!retry.IsSuccessStatusCode)
            {
                throw ResetFailed(retry.StatusCode, legacy);
            }

            return;
        }

        if (legacy is null)
        {
            throw NoReset(contract);
        }

        using var fallback = await PostAsync(baseUrl, legacy, ct).ConfigureAwait(false);
        if (!fallback.IsSuccessStatusCode)
        {
            throw ResetFailed(fallback.StatusCode, legacy);
        }
    }

    /// <summary>
    /// Fetches the PEM certificate the emulator serves HTTPS with, from <c>/_floci/tls-cert</c> or the
    /// cloud's legacy path.
    /// </summary>
    /// <param name="baseUrl">The emulator's base URL.</param>
    /// <param name="enableTlsHint">How to enable TLS on this cloud, for the error message.</param>
    /// <param name="tlsEnabled">
    /// Whether the container was configured with TLS, when the caller knows: <see langword="false" />
    /// fails at once, without a request; <see langword="null" /> leaves it to the emulator's answer.
    /// </param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The PEM-encoded TLS certificate.</returns>
    /// <exception cref="InvalidOperationException">TLS is not enabled or the certificate is not available.</exception>
    public async Task<string> GetTlsCertificateAsync(
        string baseUrl, string enableTlsHint, bool? tlsEnabled = null, CancellationToken ct = default)
    {
        if (tlsEnabled == false)
        {
            throw new InvalidOperationException("TLS is not enabled. " + enableTlsHint);
        }

        await DecideByHealthAsync(baseUrl, ct).ConfigureAwait(false);
        var contract = Cloud.ContractPaths.TlsCert!;
        var legacy = Cloud.LegacyPaths.TlsCert;

        if (Mode != ControlPlaneMode.Legacy && !_legacyTlsCert)
        {
            using var response = await _http.GetAsync(Url(baseUrl, contract), ct).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
            {
                return body;
            }

            // A contract image answers 404 while TLS is off: only an undecided image gets a second try.
            if (response.StatusCode != HttpStatusCode.NotFound || Mode != ControlPlaneMode.Unknown || legacy is null || legacy == contract)
            {
                throw TlsCertificateUnavailable(response.StatusCode, body, enableTlsHint);
            }
        }

        if (legacy is null)
        {
            throw new InvalidOperationException(
                $"TLS certificate not available: this {Product} image predates {contract} and has no certificate endpoint.");
        }

        using var fallback = await _http.GetAsync(Url(baseUrl, legacy), ct).ConfigureAwait(false);
        var fallbackBody = await fallback.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (fallback.StatusCode != HttpStatusCode.NotFound)
        {
            // Kept for this path for the container's life (floci/floci before 2.6.0: /_floci/ca.pem).
            _legacyTlsCert = true;
        }

        return fallback.IsSuccessStatusCode
            ? fallbackBody
            : throw TlsCertificateUnavailable(fallback.StatusCode, fallbackBody, enableTlsHint);
    }

    private string Product => CloudDescriptor.ProductName(Cloud.Name);

    private static string Url(string baseUrl, string path) => baseUrl.TrimEnd('/') + path;

    private NotSupportedException NoReset(string contract) =>
        new($"This {Product} image has no state reset; {contract} needs a newer image.");

    private static InvalidOperationException ResetFailed(HttpStatusCode status, string path) =>
        new($"State reset failed with HTTP {(int)status} at {path}.");

    private static InvalidOperationException TlsCertificateUnavailable(HttpStatusCode status, string body, string hint) =>
        new($"TLS certificate not available (HTTP {(int)status}): {body}. {hint}");

    private bool IsPreContractAzureHealth(string body)
    {
        if (Cloud.Name != "az")
        {
            return false;
        }

        try
        {
            using var answer = JsonDocument.Parse(body);
            return answer.RootElement.ValueKind == JsonValueKind.Object
                && answer.RootElement.TryGetProperty("version", out var version)
                && version.ValueKind == JsonValueKind.String
                && Version.TryParse(version.GetString(), out var released)
                && released.Major == 0 && released.Minor < 18;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>
    /// Records what an answer on a contract path says about the image, when its legacy path differs:
    /// a 404 means legacy, anything else contract. The first such answer decides.
    /// </summary>
    private void Observe(string contractPath, string? legacyPath, HttpStatusCode status)
    {
        if (string.Equals(contractPath, legacyPath, StringComparison.Ordinal))
        {
            return;
        }

        Decide(status == HttpStatusCode.NotFound ? ControlPlaneMode.Legacy : ControlPlaneMode.Contract);
    }

    /// <summary>Records the mode unless it is already decided: the first decision wins.</summary>
    private void Decide(ControlPlaneMode mode) =>
        Interlocked.CompareExchange(ref _mode, (int)mode, (int)ControlPlaneMode.Unknown);

    /// <summary>
    /// Decides the mode from <c>/_floci/health</c> when the readiness wait did not (a caller replaced
    /// it) and health can tell, i.e. the cloud's legacy health path differs.
    /// </summary>
    private async Task DecideByHealthAsync(string baseUrl, CancellationToken ct)
    {
        var path = Cloud.ContractPaths.Health;
        if (Mode != ControlPlaneMode.Unknown || string.Equals(path, Cloud.LegacyPaths.Health, StringComparison.Ordinal))
        {
            return;
        }

        try
        {
            using var response = await _http.GetAsync(Url(baseUrl, path), ct).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (IsForeignUnavailable(response.StatusCode, body))
            {
                await ProbeLegacyHealthAsync(baseUrl, _http, ct).ConfigureAwait(false);
                return;
            }

            Observe(path, Cloud.LegacyPaths.Health, response.StatusCode);
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is TaskCanceledException && !ct.IsCancellationRequested))
        {
            // Undecided; the call itself reports the failure.
        }
    }

    /// <summary>
    /// Asks the legacy health path after an unclear contract answer, when it is a different path:
    /// any answer but 404 marks the image as legacy. Returns whether that answer means ready.
    /// </summary>
    private async Task<bool> ProbeLegacyHealthAsync(string baseUrl, HttpClient http, CancellationToken ct)
    {
        var path = Cloud.LegacyPaths.Health;
        if (string.Equals(path, Cloud.ContractPaths.Health, StringComparison.Ordinal))
        {
            return false;
        }

        try
        {
            using var response = await http.GetAsync(Url(baseUrl, path), ct).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            Decide(ControlPlaneMode.Legacy);
            CheckCloud(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
            return response.StatusCode == HttpStatusCode.OK;
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is TaskCanceledException && !ct.IsCancellationRequested))
        {
            return false;
        }
    }

    /// <summary>
    /// Returns whether a health answer is a 503 that is not the contract's <c>DOWN</c>: the contract
    /// answers 503 only with a JSON body whose <c>status</c> is <c>UP</c> or <c>DOWN</c>.
    /// </summary>
    private static bool IsForeignUnavailable(HttpStatusCode status, string body)
    {
        if (status != HttpStatusCode.ServiceUnavailable)
        {
            return false;
        }

        try
        {
            using var json = JsonDocument.Parse(body);
            return !(json.RootElement.ValueKind == JsonValueKind.Object
                && json.RootElement.TryGetProperty("status", out var value)
                && value.ValueKind == JsonValueKind.String
                && (value.GetString() is "UP" or "DOWN"));
        }
        catch (JsonException)
        {
            return true;
        }
    }

    private Task<HttpResponseMessage> PostAsync(string baseUrl, string path, CancellationToken ct) =>
        _http.PostAsync(Url(baseUrl, path), content: null, ct);

    /// <summary>
    /// Fails when a health body names another cloud than this one, e.g. floci-az answering where
    /// floci (aws) was expected. A body that is not JSON or has no <c>cloud</c> passes.
    /// </summary>
    private void CheckCloud(string body)
    {
        string? answered = null;
        try
        {
            using var json = JsonDocument.Parse(body);
            if (json.RootElement.ValueKind == JsonValueKind.Object
                && json.RootElement.TryGetProperty("cloud", out var cloud)
                && cloud.ValueKind == JsonValueKind.String)
            {
                answered = cloud.GetString();
            }
        }
        catch (JsonException)
        {
            return;
        }

        if (!string.IsNullOrEmpty(answered) && !string.Equals(answered, Cloud.Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"port {Cloud.Port} answered as {CloudDescriptor.ProductName(answered!)}, expected {Product}.");
        }
    }
}
