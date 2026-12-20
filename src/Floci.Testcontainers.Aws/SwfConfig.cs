using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SWF service.</summary>
[PublicAPI]
public sealed record SwfConfig : FlociServiceConfig
{
    /// <summary>Gets the timeout sweep enabled setting.</summary>
    public bool TimeoutSweepEnabled { get; init; } = true;

    /// <summary>Gets the timeout sweep interval seconds setting.</summary>
    public long TimeoutSweepIntervalSeconds { get; init; } = 1;

    /// <inheritdoc />
    protected override string ServiceKey => "SWF";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "TIMEOUT_SWEEP_ENABLED"] = TimeoutSweepEnabled ? "true" : "false";
        env[prefix + "TIMEOUT_SWEEP_INTERVAL_SECONDS"] = TimeoutSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
