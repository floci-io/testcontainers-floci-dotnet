using System;
using System.Threading;
using System.Threading.Tasks;
using DotNet.Testcontainers.Containers;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <inheritdoc cref="DockerContainer" />
/// <remarks>
/// On each managed start, the emulator receives its randomly mapped endpoint as <c>FLOCI_BASE_URL</c>.
/// Setting <c>FLOCI_BASE_URL</c> or <c>FLOCI_HOSTNAME</c> explicitly bypasses this startup wrapper.
/// A hostname can intentionally advertise a sibling-container alias with its internal port.
/// For a custom hostname with a published host port, supply the complete <c>FLOCI_BASE_URL</c>.
/// Reused containers and read-only root filesystems also require an explicit advertised endpoint.
/// Restart through <see cref="DockerContainer.StartAsync" /> to refresh the mapped endpoint.
/// </remarks>
[PublicAPI]
public sealed class FlociContainer : DockerContainer, IFlociControlPlaneContainer
{
    private readonly FlociControlPlane _controlPlane = new(AwsCloud.Descriptor);

    private readonly FlociConfiguration _configuration;

    private readonly FlociBaseUrlStartup _baseUrlStartup;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlociContainer" /> class.
    /// </summary>
    /// <param name="configuration">The container configuration.</param>
    public FlociContainer(FlociConfiguration configuration)
        : this(configuration, new FlociBaseUrlStartup(configuration))
    {
    }

    private FlociContainer(FlociConfiguration configuration, FlociBaseUrlStartup startup)
        : base(startup.Configure())
    {
        _configuration = configuration;
        _baseUrlStartup = startup;
    }

    /// <inheritdoc />
    protected override async Task<string> UnsafeCreateContainerAsync(CancellationToken ct = default)
    {
        _baseUrlStartup.CreationToken = ct;
        return await base.UnsafeCreateContainerAsync(ct).ConfigureAwait(false);
    }

    /// <inheritdoc />
    protected override async Task UnsafeStartContainerAsync(CancellationToken ct = default)
    {
        if (_baseUrlStartup.Wrapped)
        {
            // Copying into a stopped container is supported by Docker. Clear the old gate
            // before start so the previous script cannot race with the new mapped endpoint.
            await CopyAsync(Array.Empty<byte>(), FlociBaseUrlStartup.ReadyPath, ct: ct).ConfigureAwait(false);
        }

        await base.UnsafeStartContainerAsync(ct).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the emulator endpoint to point the AWS SDK for .NET at (the <c>ServiceURL</c>).
    /// </summary>
    /// <returns>The endpoint, e.g. <c>http://localhost:32768</c>.</returns>
    public string GetEndpoint()
    {
        return new UriBuilder(Uri.UriSchemeHttp, Hostname, GetMappedPublicPort(FlociBuilder.FlociPort)).ToString();
    }

    /// <summary>
    /// Gets the default AWS region the emulator advertises.
    /// </summary>
    public string Region => _configuration.Region ?? "us-east-1";

    /// <summary>
    /// Gets the default AWS account id the emulator advertises.
    /// </summary>
    public string AccountId => _configuration.AccountId ?? "000000000000";

    /// <summary>
    /// Gets the default availability zone the emulator advertises.
    /// </summary>
    public string AvailabilityZone => _configuration.AvailabilityZone ?? "us-east-1a";

    /// <summary>
    /// Gets the access key for the emulator. Floci accepts any credentials; this is a conventional dummy value.
    /// </summary>
    public string AccessKey => "test";

    /// <summary>
    /// Gets the secret key for the emulator. Floci accepts any credentials; this is a conventional dummy value.
    /// </summary>
    public string SecretKey => "test";

    /// <summary>
    /// Gets the prefix of the sibling containers' names (<c>FLOCI_DOCKER_RESOURCE_NAMESPACE</c>).
    /// </summary>
    public string? ResourceNamespace =>
        _configuration.Environments.TryGetValue(AwsCloud.Descriptor.ResourceNamespaceEnv, out var ns) ? ns : null;

    /// <summary>
    /// Wipes all emulator state (buckets, queues, tables, ...) without restarting the container.
    /// Needs <c>floci/floci</c> 1.5.29 or later.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task that completes once the state is reset.</returns>
    public Task ResetAsync(CancellationToken ct = default)
    {
        return _controlPlane.ResetAsync(GetEndpoint(), ct);
    }

    /// <summary>
    /// Fetches the PEM-encoded certificate HTTPS clients must trust, from <c>/_floci/tls-cert</c>
    /// (images before 2.6.0: <c>/_floci/ca.pem</c>). The emulator serves HTTPS on its port only
    /// while <c>FLOCI_TLS_ENABLED=true</c>; without it this fails at once, without asking the emulator.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The PEM-encoded TLS certificate.</returns>
    /// <exception cref="InvalidOperationException">TLS is not enabled or the certificate is not available.</exception>
    public Task<string> GetTlsCertificateAsync(CancellationToken ct = default)
    {
        return _controlPlane.GetTlsCertificateAsync(
            GetEndpoint(),
            "Enable TLS with WithEnvironment(\"FLOCI_TLS_ENABLED\", \"true\").",
            AwsCloud.Descriptor.TlsEnabled(_configuration.Environments),
            ct);
    }

    /// <inheritdoc />
    FlociControlPlane IFlociControlPlaneContainer.ControlPlane => _controlPlane;

    /// <summary>
    /// Stops and removes the emulator, then removes the sibling containers it spawned (those
    /// labelled with its <see cref="ResourceNamespace" />). Containers sharing a namespace set
    /// through <see cref="FlociBuilder.WithResourceNamespace" /> lose their siblings too.
    /// </summary>
    /// <returns>A task that represents the asynchronous dispose operation.</returns>
    protected override async ValueTask DisposeAsyncCore()
    {
        try
        {
            await base.DisposeAsyncCore().ConfigureAwait(false);
        }
        finally
        {
            var resourceNamespace = ResourceNamespace;
            if (!string.IsNullOrEmpty(resourceNamespace))
            {
                await FlociHost.RemoveSiblingContainersAsync(_configuration.DockerEndpointAuthConfig, resourceNamespace!)
                    .ConfigureAwait(false);
            }
        }
    }
}
