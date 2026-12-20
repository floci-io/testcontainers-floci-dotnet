using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's APPLICATIONAUTOSCALING service.</summary>
[PublicAPI]
public sealed record ApplicationAutoScalingConfig : FlociServiceConfig
{
    /// <summary>Gets the scheduled action interval seconds setting.</summary>
    public long ScheduledActionIntervalSeconds { get; init; } = 1;

    /// <inheritdoc />
    protected override string ServiceKey => "APPLICATIONAUTOSCALING";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "SCHEDULED_ACTION_INTERVAL_SECONDS"] = ScheduledActionIntervalSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
