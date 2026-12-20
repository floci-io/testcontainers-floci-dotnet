using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Compute Engine emulation.
/// </summary>
/// <remarks>
/// Compute is mocked by default. Set <see cref="GcpMockableServiceConfig.Mock" /> to false to launch
/// real VM containers; the builder then mounts the Docker socket automatically.
/// Apply via <see cref="FlociGcpBuilder.WithCompute(ComputeConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record ComputeConfig : GcpMockableServiceConfig
{
    /// <summary>Initializes the emulator default mock compute configuration.</summary>
    public ComputeConfig() { Mock = true; }

    /// <summary>Gets the operation delay ms setting.</summary>
    public long OperationDelayMs { get; init; } = 50;

    /// <summary>Gets the regions setting.</summary>
    public IReadOnlyList<string>? Regions { get; init; }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "debian:12";

    /// <summary>Gets the image catalog path setting.</summary>
    public string? ImageCatalogPath { get; init; }

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <summary>Gets the instance resource limits setting.</summary>
    public bool InstanceResourceLimits { get; init; } = true;

    /// <summary>Gets the allow privileged containers setting.</summary>
    public bool AllowPrivilegedContainers { get; init; } = false;

    /// <summary>Gets the reconcile containers on startup setting.</summary>
    public bool ReconcileContainersOnStartup { get; init; } = true;

    /// <summary>Gets the launch timeout setting.</summary>
    public TimeSpan LaunchTimeout { get; init; } = TimeSpan.FromMinutes(5);

    /// <summary>Gets the startup script timeout setting.</summary>
    public TimeSpan StartupScriptTimeout { get; init; } = TimeSpan.FromMinutes(30);

    /// <summary>Gets the shutdown script timeout setting.</summary>
    public TimeSpan ShutdownScriptTimeout { get; init; } = TimeSpan.FromSeconds(90);

    /// <summary>Gets the metadata server enabled setting.</summary>
    public bool MetadataServerEnabled { get; init; } = true;

    /// <summary>Gets the metadata server default wait timeout setting.</summary>
    public TimeSpan MetadataServerDefaultWaitTimeout { get; init; } = TimeSpan.FromSeconds(300);

    /// <summary>Gets inline image catalog JSON to copy into the emulator before startup.</summary>
    /// <remarks>An explicit WithEnvironment destination belongs to the caller and suppresses this generated copy,
    /// including when the explicit path equals the generated one. Map or copy that file explicitly.</remarks>
    public string? ImageCatalog { get; init; }

    internal string? ResolvedImageCatalogPath => ImageCatalogPath ?? (ImageCatalog is not null ? "/tmp/floci-gcp-compute-image-catalog.json" : null);

    /// <inheritdoc />
    internal override string ResourceEnvironmentKey => "FLOCI_GCP_SERVICES_COMPUTE_IMAGE_CATALOG_PATH";

    /// <inheritdoc />
    internal override IReadOnlyDictionary<string, byte[]> ResourceMappings => ImageCatalog is null
        ? new Dictionary<string, byte[]>()
        : new Dictionary<string, byte[]> { [ResolvedImageCatalogPath!] = Encoding.UTF8.GetBytes(ImageCatalog) };

    /// <inheritdoc />
    protected override string ServiceKey => "COMPUTE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "OPERATION_DELAY_MS"] = OperationDelayMs.ToString(CultureInfo.InvariantCulture);
        if (Regions is not null)
        {
            env[prefix + "REGIONS"] = String.Join(",", Regions);
        }
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        if (ResolvedImageCatalogPath is not null)
        {
            env[prefix + "IMAGE_CATALOG_PATH"] = ResolvedImageCatalogPath;
        }
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "INSTANCE_RESOURCE_LIMITS"] = InstanceResourceLimits ? "true" : "false";
        env[prefix + "ALLOW_PRIVILEGED_CONTAINERS"] = AllowPrivilegedContainers ? "true" : "false";
        env[prefix + "RECONCILE_CONTAINERS_ON_STARTUP"] = ReconcileContainersOnStartup ? "true" : "false";
        env[prefix + "LAUNCH_TIMEOUT"] = Format(LaunchTimeout);
        env[prefix + "STARTUP_SCRIPT_TIMEOUT"] = Format(StartupScriptTimeout);
        env[prefix + "SHUTDOWN_SCRIPT_TIMEOUT"] = Format(ShutdownScriptTimeout);
        env[prefix + "METADATA_SERVER_ENABLED"] = MetadataServerEnabled ? "true" : "false";
        env[prefix + "METADATA_SERVER_DEFAULT_WAIT_TIMEOUT"] = Format(MetadataServerDefaultWaitTimeout);
    }

    private static string Format(TimeSpan value) => value.Ticks % TimeSpan.TicksPerSecond == 0
        ? ((long)value.TotalSeconds).ToString(CultureInfo.InvariantCulture) + "s"
        : ((long)value.TotalMilliseconds).ToString(CultureInfo.InvariantCulture) + "ms";
}
