using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Core;

/// <summary>
/// Readiness shared by the Floci cloud packages, including init readiness after each module's plain-HTTP health wait.
/// </summary>
[PublicAPI]
public static class FlociReadiness
{
    /// <summary>
    /// Returns <paramref name="current" />, followed by a wait for health over HTTPS when
    /// TLS is enabled in <paramref name="env" /> (see <see cref="CloudDescriptor.TlsEnabled" />).
    /// </summary>
    /// <remarks>
    /// With TLS enabled an emulator answers HTTP and HTTPS on the same port through a proxy that
    /// looks at the first byte of each connection. The proxy accepts connections, and plain HTTP
    /// is healthy, a few hundred milliseconds before the HTTPS backend listens; a TLS handshake in
    /// that window is closed mid-way. Waiting for one HTTPS request to succeed closes the window.
    /// The probe does not validate the certificate, which is self-signed by default.
    /// </remarks>
    /// <param name="cloud">The emulator's descriptor.</param>
    /// <param name="env">The container environment, as it will be when the container starts.</param>
    /// <param name="current">The wait strategies configured so far.</param>
    /// <returns>The wait strategies to start the container with.</returns>
    public static IEnumerable<WaitStrategy> WithHttpsWhenTlsEnabled(
        CloudDescriptor cloud,
        IReadOnlyDictionary<string, string> env,
        IEnumerable<WaitStrategy> current)
    {
        if (!cloud.TlsEnabled(env))
        {
            return current;
        }

        var https = Wait.ForUnixContainer().AddCustomWaitStrategy(new HealthWait(cloud, AnyCertificate.Value, tls: true)).Build();

        return current.Concat(https).ToArray();
    }

    /// <summary>Accepts any certificate: the emulator's is self-signed by default.</summary>
    private static readonly Lazy<HttpClient> AnyCertificate = new(() => new HttpClient(
        new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, _) => true })
    {
        Timeout = TimeSpan.FromSeconds(10),
    });

    private static readonly HttpClient PlainHttp = new() { Timeout = TimeSpan.FromSeconds(10) };

    /// <summary>
    /// Containers that do not keep a control plane themselves get one here, so a wait strategy
    /// shared by several containers still decides per container.
    /// </summary>
    private static readonly ConditionalWeakTable<IContainer, FlociControlPlane> Detached = new();

    /// <summary>
    /// Returns the readiness wait every Floci container starts with: <c>GET /_floci/health</c> answers
    /// 200, or, once it has answered 404 (an image older than the contract), the cloud's legacy health
    /// path does. Init must then report completed.ready, unless that image has no init endpoint.
    /// The switch is kept in the container's control plane, which its reset and TLS
    /// certificate calls then follow.
    /// </summary>
    /// <param name="cloud">The emulator's descriptor.</param>
    /// <returns>The wait condition, for <c>AddCustomWaitStrategy</c>.</returns>
    internal static IWaitUntil UntilHealthy(CloudDescriptor cloud) => new HealthWait(cloud, PlainHttp, tls: false);

    /// <summary>Gets the control plane of <paramref name="container" />.</summary>
    /// <param name="cloud">The emulator's descriptor.</param>
    /// <param name="container">The container.</param>
    /// <returns>The container's own control plane, or one kept for it here.</returns>
    internal static FlociControlPlane ControlPlaneOf(CloudDescriptor cloud, IContainer container) =>
        container is IFlociControlPlaneContainer owner
            ? owner.ControlPlane
            : Detached.GetValue(container, _ => new FlociControlPlane(cloud));

    private sealed class HealthWait : IWaitUntil
    {
        private readonly CloudDescriptor _cloud;

        private readonly HttpClient _http;

        private readonly bool _tls;

        public HealthWait(CloudDescriptor cloud, HttpClient http, bool tls)
        {
            _cloud = cloud;
            _http = http;
            _tls = tls;
        }

        public Task<bool> UntilAsync(IContainer container)
        {
            var scheme = _tls ? Uri.UriSchemeHttps : Uri.UriSchemeHttp;
            var baseUrl = FlociHost.BaseUrl(scheme, container.Hostname, container.GetMappedPublicPort(_cloud.Port));
            return _tls
                ? ControlPlaneOf(_cloud, container).ProbeHealthAsync(baseUrl, _http)
                : ControlPlaneOf(_cloud, container).ProbeReadyAsync(baseUrl, _http);
        }
    }
}
