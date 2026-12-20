using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's REDSHIFT_SERVERLESS service.</summary>
[PublicAPI]
public sealed record RedshiftServerlessConfig : FlociServiceConfig
{
    /// <summary>Gets the snapshot expiration enabled setting.</summary>
    public bool SnapshotExpirationEnabled { get; init; } = true;

    /// <summary>Gets the snapshot expiration sweep interval seconds setting.</summary>
    public int SnapshotExpirationSweepIntervalSeconds { get; init; } = 60;

    /// <summary>Gets the snapshot copy enabled setting.</summary>
    public bool SnapshotCopyEnabled { get; init; } = true;

    /// <summary>Gets the snapshot copy sweep interval seconds setting.</summary>
    public int SnapshotCopySweepIntervalSeconds { get; init; } = 60;

    /// <summary>Gets the scheduled actions enabled setting.</summary>
    public bool ScheduledActionsEnabled { get; init; } = true;

    /// <summary>Gets the scheduled action sweep interval seconds setting.</summary>
    public int ScheduledActionSweepIntervalSeconds { get; init; } = 60;

    /// <inheritdoc />
    protected override string ServiceKey => "REDSHIFT_SERVERLESS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "SNAPSHOT_EXPIRATION_ENABLED"] = SnapshotExpirationEnabled ? "true" : "false";
        env[prefix + "SNAPSHOT_EXPIRATION_SWEEP_INTERVAL_SECONDS"] = SnapshotExpirationSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SNAPSHOT_COPY_ENABLED"] = SnapshotCopyEnabled ? "true" : "false";
        env[prefix + "SNAPSHOT_COPY_SWEEP_INTERVAL_SECONDS"] = SnapshotCopySweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SCHEDULED_ACTIONS_ENABLED"] = ScheduledActionsEnabled ? "true" : "false";
        env[prefix + "SCHEDULED_ACTION_SWEEP_INTERVAL_SECONDS"] = ScheduledActionSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
