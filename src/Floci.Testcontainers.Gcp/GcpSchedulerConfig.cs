using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Cloud Scheduler emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociGcpBuilder.WithScheduler(GcpSchedulerConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record GcpSchedulerConfig : GcpServiceConfig
{
    /// <summary>Gets the invocation enabled setting.</summary>
    public bool InvocationEnabled { get; init; } = true;

    /// <summary>Gets the tick interval seconds setting.</summary>
    public long TickIntervalSeconds { get; init; } = 10;

    /// <inheritdoc />
    protected override string ServiceKey => "SCHEDULER";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "INVOCATION_ENABLED"] = InvocationEnabled ? "true" : "false";
        env[prefix + "TICK_INTERVAL_SECONDS"] = TickIntervalSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
