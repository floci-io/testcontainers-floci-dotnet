using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's REDSHIFT service.</summary>
[PublicAPI]
public sealed record RedshiftConfig : FlociServiceConfig
{
    /// <summary>Gets the default port setting.</summary>
    public int DefaultPort { get; init; } = 5439;

    /// <summary>Gets the image version setting.</summary>
    public string ImageVersion { get; init; } = "postgres:15-alpine";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <summary>Gets the poll interval ms setting.</summary>
    public long PollIntervalMs { get; init; } = 1000;

    /// <summary>Gets the default credential duration seconds setting.</summary>
    public int DefaultCredentialDurationSeconds { get; init; } = 900;

    /// <summary>Gets the proxy handshake timeout millis setting.</summary>
    public int ProxyHandshakeTimeoutMillis { get; init; } = 10000;

    /// <summary>Gets the proxy backend connect timeout millis setting.</summary>
    public int ProxyBackendConnectTimeoutMillis { get; init; } = 5000;

    /// <summary>Gets the proxy max connections setting.</summary>
    public int ProxyMaxConnections { get; init; } = 2000;

    /// <summary>Gets the spectrum max rows setting.</summary>
    public long SpectrumMaxRows { get; init; } = 1000000;

    /// <summary>Gets the automated snapshots enabled setting.</summary>
    public bool AutomatedSnapshotsEnabled { get; init; } = true;

    /// <summary>Gets the cloudwatch metrics enabled setting.</summary>
    public bool CloudwatchMetricsEnabled { get; init; } = true;

    /// <summary>Gets the snapshot sweep interval seconds setting.</summary>
    public long SnapshotSweepIntervalSeconds { get; init; } = 60;

    /// <summary>Gets the snapshot copy enabled setting.</summary>
    public bool SnapshotCopyEnabled { get; init; } = true;

    /// <summary>Gets the snapshot copy sweep interval seconds setting.</summary>
    public long SnapshotCopySweepIntervalSeconds { get; init; } = 60;

    /// <summary>Gets the scheduled actions enabled setting.</summary>
    public bool ScheduledActionsEnabled { get; init; } = true;

    /// <summary>Gets the scheduled action sweep interval seconds setting.</summary>
    public long ScheduledActionSweepIntervalSeconds { get; init; } = 60;

    /// <summary>Gets the spectrum lake formation enforcement setting.</summary>
    public bool SpectrumLakeFormationEnforcement { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "REDSHIFT";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => true;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "DEFAULT_PORT"] = DefaultPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "IMAGE_VERSION"] = ImageVersion;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "POLL_INTERVAL_MS"] = PollIntervalMs.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DEFAULT_CREDENTIAL_DURATION_SECONDS"] = DefaultCredentialDurationSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "PROXY_HANDSHAKE_TIMEOUT_MILLIS"] = ProxyHandshakeTimeoutMillis.ToString(CultureInfo.InvariantCulture);
        env[prefix + "PROXY_BACKEND_CONNECT_TIMEOUT_MILLIS"] = ProxyBackendConnectTimeoutMillis.ToString(CultureInfo.InvariantCulture);
        env[prefix + "PROXY_MAX_CONNECTIONS"] = ProxyMaxConnections.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SPECTRUM_MAX_ROWS"] = SpectrumMaxRows.ToString(CultureInfo.InvariantCulture);
        env[prefix + "AUTOMATED_SNAPSHOTS_ENABLED"] = AutomatedSnapshotsEnabled ? "true" : "false";
        env[prefix + "CLOUDWATCH_METRICS_ENABLED"] = CloudwatchMetricsEnabled ? "true" : "false";
        env[prefix + "SNAPSHOT_SWEEP_INTERVAL_SECONDS"] = SnapshotSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SNAPSHOT_COPY_ENABLED"] = SnapshotCopyEnabled ? "true" : "false";
        env[prefix + "SNAPSHOT_COPY_SWEEP_INTERVAL_SECONDS"] = SnapshotCopySweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SCHEDULED_ACTIONS_ENABLED"] = ScheduledActionsEnabled ? "true" : "false";
        env[prefix + "SCHEDULED_ACTION_SWEEP_INTERVAL_SECONDS"] = ScheduledActionSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SPECTRUM_LAKE_FORMATION_ENFORCEMENT"] = SpectrumLakeFormationEnforcement ? "true" : "false";
    }
}
