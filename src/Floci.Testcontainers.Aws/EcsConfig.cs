using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's ECS emulation.
/// </summary>
/// <remarks>
/// ECS supports two modes: real mode (the default) spawns actual Docker containers per task via
/// the Docker socket; mock mode returns tasks in RUNNING state immediately without starting any
/// containers. Real mode requires the Docker socket (mounted automatically).
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithEcs(new EcsConfig { Mock = true })
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record EcsConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets a value indicating whether ECS tasks go straight to RUNNING without starting real
    /// Docker containers. Defaults to <see langword="false" />.
    /// </summary>
    public bool Mock { get; init; }

    /// <summary>
    /// Gets the default task memory size in megabytes. Defaults to <c>512</c>.
    /// </summary>
    public int MemoryMb { get; init; } = 512;

    /// <summary>
    /// Gets the default task CPU units. Defaults to <c>256</c>.
    /// </summary>
    public int CpuUnits { get; init; } = 256;

    /// <summary>
    /// Gets the Docker network that spawned task containers join, or <see langword="null" />
    /// to use the default bridge network.
    /// </summary>
    public string? DockerNetwork { get; init; }

    /// <summary>Gets publish awsvpc ports to host; null preserves the emulator default.</summary>
    public bool? PublishAwsvpcPortsToHost { get; init; }

    /// <summary>Gets host volume roots; null preserves the emulator default.</summary>
    public IReadOnlyList<string>? HostVolumeRoots { get; init; }

    /// <summary>Gets allow unsafe host volumes; null preserves the emulator default.</summary>
    public bool? AllowUnsafeHostVolumes { get; init; }

    /// <summary>Gets reconcile containers on startup; null preserves the emulator default.</summary>
    public bool? ReconcileContainersOnStartup { get; init; }

    /// <summary>Gets image pull behavior; null preserves the emulator default.</summary>
    public string? ImagePullBehavior { get; init; }

    /// <summary>Gets task role credentials enabled; null preserves the emulator default.</summary>
    public bool? TaskRoleCredentialsEnabled { get; init; }

    /// <summary>Gets task role credentials ttl seconds; null preserves the emulator default.</summary>
    public long? TaskRoleCredentialsTtlSeconds { get; init; }

    /// <summary>Gets task role credentials port; null preserves the emulator default.</summary>
    public int? TaskRoleCredentialsPort { get; init; }

    /// <summary>Gets task role credentials proxy image; null preserves the emulator default.</summary>
    public string? TaskRoleCredentialsProxyImage { get; init; }

    /// <summary>Gets dynamic awsvpc host ports; null preserves the emulator default.</summary>
    public bool? DynamicAwsvpcHostPorts { get; init; }

    /// <summary>Gets host port bind address; null preserves the emulator default.</summary>
    public string? HostPortBindAddress { get; init; }

    /// <summary>Gets allow privileged containers; null preserves the emulator default.</summary>
    public bool? AllowPrivilegedContainers { get; init; }

    /// <summary>
    /// Gets a value indicating whether the containers of an <c>awsvpc</c> task share one network
    /// namespace. Defaults to <see langword="false" />.
    /// </summary>
    public bool SharedTaskNetwork { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "ECS";

    /// <inheritdoc />
    /// <remarks>
    /// Mock mode returns RUNNING without launching any container, so no Docker socket is needed.
    /// Real mode spawns actual task containers and requires socket access.
    /// </remarks>
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (PublishAwsvpcPortsToHost is not null) { env[prefix + "PUBLISH_AWSVPC_PORTS_TO_HOST"] = (PublishAwsvpcPortsToHost.Value ? "true" : "false"); }
        if (HostVolumeRoots is not null) { env[prefix + "HOST_VOLUME_ROOTS"] = string.Join(",", HostVolumeRoots); }
        if (AllowUnsafeHostVolumes is not null) { env[prefix + "ALLOW_UNSAFE_HOST_VOLUMES"] = (AllowUnsafeHostVolumes.Value ? "true" : "false"); }
        if (ReconcileContainersOnStartup is not null) { env[prefix + "RECONCILE_CONTAINERS_ON_STARTUP"] = (ReconcileContainersOnStartup.Value ? "true" : "false"); }
        if (ImagePullBehavior is not null) { env[prefix + "IMAGE_PULL_BEHAVIOR"] = ImagePullBehavior; }
        if (TaskRoleCredentialsEnabled is not null) { env[prefix + "TASK_ROLE_CREDENTIALS_ENABLED"] = (TaskRoleCredentialsEnabled.Value ? "true" : "false"); }
        if (TaskRoleCredentialsTtlSeconds is not null) { env[prefix + "TASK_ROLE_CREDENTIALS_TTL_SECONDS"] = TaskRoleCredentialsTtlSeconds.Value.ToString(CultureInfo.InvariantCulture); }
        if (TaskRoleCredentialsPort is not null) { env[prefix + "TASK_ROLE_CREDENTIALS_PORT"] = TaskRoleCredentialsPort.Value.ToString(CultureInfo.InvariantCulture); }
        if (TaskRoleCredentialsProxyImage is not null) { env[prefix + "TASK_ROLE_CREDENTIALS_PROXY_IMAGE"] = TaskRoleCredentialsProxyImage; }
        if (DynamicAwsvpcHostPorts is not null) { env[prefix + "DYNAMIC_AWSVPC_HOST_PORTS"] = (DynamicAwsvpcHostPorts.Value ? "true" : "false"); }
        if (HostPortBindAddress is not null) { env[prefix + "HOST_PORT_BIND_ADDRESS"] = HostPortBindAddress; }
        if (AllowPrivilegedContainers is not null) { env[prefix + "ALLOW_PRIVILEGED_CONTAINERS"] = (AllowPrivilegedContainers.Value ? "true" : "false"); }
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "DEFAULT_MEMORY_MB"] = MemoryMb.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DEFAULT_CPU_UNITS"] = CpuUnits.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SHARED_TASK_NETWORK"] = SharedTaskNetwork ? "true" : "false";

        if (!string.IsNullOrEmpty(DockerNetwork))
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork!;
        }
    }
}
