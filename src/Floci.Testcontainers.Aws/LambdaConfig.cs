using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's Lambda emulation.
/// </summary>
/// <remarks>
/// Lambda is a container-based service: Floci runs each function's real AWS Lambda runtime
/// container (pulled from public ECR on first invoke) via the Docker daemon, so the Docker
/// socket is mounted automatically. Invocations are proxied through the Floci gateway, so the
/// Runtime API ports do not need publishing unless <see cref="ExposeRuntimePorts" /> is set.
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithLambda(new LambdaConfig { MemoryMb = 256, TimeoutSeconds = 10 })
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record LambdaConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets a value indicating whether function containers are removed after each invocation.
    /// Defaults to <see langword="false" /> (a warm container is reused).
    /// </summary>
    public bool Ephemeral { get; init; }

    /// <summary>
    /// Gets the default function memory size in megabytes. Defaults to <c>128</c>.
    /// </summary>
    public int MemoryMb { get; init; } = 128;

    /// <summary>
    /// Gets the default function timeout in seconds. Defaults to <c>3</c>.
    /// </summary>
    public int TimeoutSeconds { get; init; } = 3;

    /// <summary>
    /// Gets the base port of the Lambda Runtime API port range. Defaults to <c>9200</c>.
    /// </summary>
    public int RuntimeApiBasePort { get; init; } = 9200;

    /// <summary>
    /// Gets the number of ports allocated to the Lambda Runtime API. Defaults to <c>10</c>.
    /// </summary>
    public int RuntimeApiPortsCount { get; init; } = 10;

    /// <summary>
    /// Gets a value indicating whether the Runtime API ports are published to the host. Defaults
    /// to <see langword="false" /> — invocations go through the gateway, so this is rarely needed.
    /// </summary>
    public bool ExposeRuntimePorts { get; init; }

    /// <summary>
    /// Gets the poll interval in milliseconds for function container status checks. Defaults to <c>1000</c>.
    /// </summary>
    public int PollIntervalMs { get; init; } = 1000;

    /// <summary>
    /// Gets the idle timeout in seconds after which unused function containers are cleaned up.
    /// Defaults to <c>300</c>.
    /// </summary>
    public int ContainerIdleTimeoutSeconds { get; init; } = 300;

    /// <summary>
    /// Gets the per-region concurrent executions ceiling. Defaults to <c>1000</c>.
    /// </summary>
    public int RegionConcurrencyLimit { get; init; } = 1000;

    /// <summary>
    /// Gets the minimum unreserved concurrency that must remain after a reservation. Defaults to <c>100</c>.
    /// </summary>
    public int UnreservedConcurrencyMin { get; init; } = 100;

    /// <summary>
    /// Gets a value indicating whether hot-reload development mode is enabled. Defaults to <see langword="false" />.
    /// </summary>
    public bool HotReloadEnabled { get; init; }

    /// <summary>
    /// Gets the optional allow-list of absolute path prefixes for hot-reload, or <see langword="null" />
    /// for no restriction.
    /// </summary>
    public IReadOnlyList<string>? HotReloadAllowedPaths { get; init; }

    /// <summary>
    /// Gets the Docker network that spawned function containers join, or <see langword="null" />
    /// for the default network.
    /// </summary>
    public string? DockerNetwork { get; init; }

    /// <summary>
    /// Gets a host path that Floci bind-mounts (read-only) into each function container at
    /// <c>/opt/aws-config</c>, or <see langword="null" /> to inject dummy credentials as usual.
    /// When set, Floci points <c>AWS_SHARED_CREDENTIALS_FILE</c> and <c>AWS_CONFIG_FILE</c> at the
    /// mounted files instead. Note: the path is resolved by the host Docker daemon, so on VM-based
    /// setups (Colima) it must be a path the VM can see, not a macOS host path.
    /// </summary>
    public string? AwsConfigPath { get; init; }

    /// <summary>
    /// Gets the highest port in the Lambda Runtime API port range.
    /// </summary>
    public int RuntimeApiMaxPort => PortRange.Maximum(RuntimeApiBasePort, RuntimeApiPortsCount);

    /// <summary>Gets durable sweep enabled; null preserves the emulator default.</summary>
    public bool? DurableSweepEnabled { get; init; }

    /// <summary>Gets durable sweep interval seconds; null preserves the emulator default.</summary>
    public long? DurableSweepIntervalSeconds { get; init; }

    /// <summary>Gets extra hosts; null preserves the emulator default.</summary>
    public IReadOnlyList<string>? ExtraHosts { get; init; }

    /// <summary>Gets ecr base uri; null preserves the emulator default.</summary>
    public string? EcrBaseUri { get; init; }

    /// <summary>Gets container name prefix; null preserves the emulator default.</summary>
    public string? ContainerNamePrefix { get; init; }

    /// <summary>Gets code volume populate concurrency; null preserves the emulator default.</summary>
    public int? CodeVolumePopulateConcurrency { get; init; }

    /// <summary>Gets zip max entries; null preserves the emulator default.</summary>
    public int? ZipMaxEntries { get; init; }

    /// <summary>Gets async retry delay seconds; null preserves the emulator default.</summary>
    public int? AsyncRetryDelaySeconds { get; init; }

    /// <summary>Gets honour architectures; null preserves the emulator default.</summary>
    public bool? HonourArchitectures { get; init; }

    /// <summary>Gets warm pool max per function; null preserves the emulator default.</summary>
    public int? WarmPoolMaxPerFunction { get; init; }

    /// <summary>Gets warm pool max total; null preserves the emulator default.</summary>
    public int? WarmPoolMaxTotal { get; init; }

    /// <summary>Gets docker flags; null preserves the emulator default.</summary>
    public string? DockerFlags { get; init; }

    /// <summary>Gets accept external layer arns; null preserves the emulator default.</summary>
    public bool? AcceptExternalLayerArns { get; init; }

    /// <summary>Gets reconcile containers on startup; null preserves the emulator default.</summary>
    public bool? ReconcileContainersOnStartup { get; init; }

    /// <summary>Gets init timeout seconds; null preserves the emulator default.</summary>
    public int? InitTimeoutSeconds { get; init; }

    /// <summary>Gets container drain timeout seconds; null preserves the emulator default.</summary>
    public int? ContainerDrainTimeoutSeconds { get; init; }

    /// <summary>Gets whether S3 events invoke Lambda synchronously when requested; defaults to true.</summary>
    public bool ReactiveS3SyncEnabled { get; init; } = true;
    /// <summary>Gets whether reactive S3 synchronization is asynchronous; defaults to false.</summary>
    public bool ReactiveS3SyncAsync { get; init; }
    /// <summary>Gets full runtime image overrides keyed by runtime or runtime.os.arch.</summary>
    public IReadOnlyDictionary<string, string>? RuntimeImages { get; init; }

    internal override IReadOnlyCollection<int> EffectiveFixedHostPorts(IReadOnlyDictionary<string, string> environment)
    {
        // A disabled typed config contributes no custom settings, so a raw re-enable publishes nothing.
        if (!(Enabled && ExposeRuntimePorts)) { return Array.Empty<int>(); }
        var first = ReadPort(environment, "RUNTIME_API_BASE_PORT", RuntimeApiBasePort);
        var last = environment.ContainsKey(EnvPrefix + "RUNTIME_API_MAX_PORT")
            ? ReadPort(environment, "RUNTIME_API_MAX_PORT", 1) : PortRange.Maximum(first, RuntimeApiPortsCount);
        return PortRange.Ports(first, last - first + 1);
    }

    /// <inheritdoc />
    protected override string ServiceKey => "LAMBDA";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => true;

    /// <inheritdoc />
    internal override IReadOnlyCollection<int> FixedHostPorts =>
        ExposeRuntimePorts
            ? PortRange.Ports(RuntimeApiBasePort, RuntimeApiPortsCount)
            : System.Array.Empty<int>();

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (DurableSweepEnabled is not null) { env[prefix + "DURABLE_SWEEP_ENABLED"] = (DurableSweepEnabled.Value ? "true" : "false"); }
        if (DurableSweepIntervalSeconds is not null) { env[prefix + "DURABLE_SWEEP_INTERVAL_SECONDS"] = DurableSweepIntervalSeconds.Value.ToString(CultureInfo.InvariantCulture); }
        if (ExtraHosts is not null) { env[prefix + "EXTRA_HOSTS"] = string.Join(",", ExtraHosts); }
        if (EcrBaseUri is not null) { env[prefix + "ECR_BASE_URI"] = EcrBaseUri; }
        if (ContainerNamePrefix is not null) { env[prefix + "CONTAINER_NAME_PREFIX"] = ContainerNamePrefix; }
        if (CodeVolumePopulateConcurrency is not null) { env[prefix + "CODE_VOLUME_POPULATE_CONCURRENCY"] = CodeVolumePopulateConcurrency.Value.ToString(CultureInfo.InvariantCulture); }
        if (ZipMaxEntries is not null) { env[prefix + "ZIP_MAX_ENTRIES"] = ZipMaxEntries.Value.ToString(CultureInfo.InvariantCulture); }
        if (AsyncRetryDelaySeconds is not null) { env[prefix + "ASYNC_RETRY_DELAY_SECONDS"] = AsyncRetryDelaySeconds.Value.ToString(CultureInfo.InvariantCulture); }
        if (HonourArchitectures is not null) { env[prefix + "HONOUR_ARCHITECTURES"] = (HonourArchitectures.Value ? "true" : "false"); }
        if (WarmPoolMaxPerFunction is not null) { env[prefix + "WARM_POOL_MAX_PER_FUNCTION"] = WarmPoolMaxPerFunction.Value.ToString(CultureInfo.InvariantCulture); }
        if (WarmPoolMaxTotal is not null) { env[prefix + "WARM_POOL_MAX_TOTAL"] = WarmPoolMaxTotal.Value.ToString(CultureInfo.InvariantCulture); }
        if (DockerFlags is not null) { env[prefix + "DOCKER_FLAGS"] = DockerFlags; }
        if (AcceptExternalLayerArns is not null) { env[prefix + "ACCEPT_EXTERNAL_LAYER_ARNS"] = (AcceptExternalLayerArns.Value ? "true" : "false"); }
        if (ReconcileContainersOnStartup is not null) { env[prefix + "RECONCILE_CONTAINERS_ON_STARTUP"] = (ReconcileContainersOnStartup.Value ? "true" : "false"); }
        if (InitTimeoutSeconds is not null) { env[prefix + "INIT_TIMEOUT_SECONDS"] = InitTimeoutSeconds.Value.ToString(CultureInfo.InvariantCulture); }
        if (ContainerDrainTimeoutSeconds is not null) { env[prefix + "CONTAINER_DRAIN_TIMEOUT_SECONDS"] = ContainerDrainTimeoutSeconds.Value.ToString(CultureInfo.InvariantCulture); }
        env[prefix + "REACTIVE_S3_SYNC_ENABLED"] = ReactiveS3SyncEnabled ? "true" : "false";
        env[prefix + "REACTIVE_S3_SYNC_ASYNC"] = ReactiveS3SyncAsync ? "true" : "false";
        if (RuntimeImages is not null)
        {
            foreach (var image in RuntimeImages)
            {
                if (string.IsNullOrWhiteSpace(image.Key)) { throw new ArgumentException("Runtime image identifiers must not be empty.", nameof(RuntimeImages)); }
                var runtime = Regex.Replace(image.Key.ToUpperInvariant(), "[^A-Z0-9]", "_");
                env[prefix + "RUNTIME_IMAGES__" + runtime + "__"] = image.Value;
            }
        }
        env[prefix + "EPHEMERAL"] = Ephemeral ? "true" : "false";
        env[prefix + "DEFAULT_MEMORY_MB"] = MemoryMb.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DEFAULT_TIMEOUT_SECONDS"] = TimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "RUNTIME_API_BASE_PORT"] = RuntimeApiBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "RUNTIME_API_MAX_PORT"] = RuntimeApiMaxPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "POLL_INTERVAL_MS"] = PollIntervalMs.ToString(CultureInfo.InvariantCulture);
        env[prefix + "CONTAINER_IDLE_TIMEOUT_SECONDS"] = ContainerIdleTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "REGION_CONCURRENCY_LIMIT"] = RegionConcurrencyLimit.ToString(CultureInfo.InvariantCulture);
        env[prefix + "UNRESERVED_CONCURRENCY_MIN"] = UnreservedConcurrencyMin.ToString(CultureInfo.InvariantCulture);
        env[prefix + "HOT_RELOAD_ENABLED"] = HotReloadEnabled ? "true" : "false";

        if (HotReloadAllowedPaths is { Count: > 0 })
        {
            env[prefix + "HOT_RELOAD_ALLOWED_PATHS"] = string.Join(",", HotReloadAllowedPaths);
        }

        if (!string.IsNullOrEmpty(DockerNetwork))
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork!;
        }

        if (!string.IsNullOrWhiteSpace(AwsConfigPath))
        {
            env[prefix + "AWS_CONFIG_PATH"] = AwsConfigPath!;
        }
    }
}
