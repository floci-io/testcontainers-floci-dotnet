using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Monitor / Log Analytics emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociAzBuilder.WithMonitor(MonitorConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record MonitorConfig : AzServiceConfig
{
    /// <summary>Gets the activity log enabled setting.</summary>
    public bool ActivityLogEnabled { get; init; } = true;

    /// <summary>Gets the activity log capacity setting.</summary>
    public int ActivityLogCapacity { get; init; } = 10000;

    /// <summary>Gets the activity log page size setting.</summary>
    public int ActivityLogPageSize { get; init; } = 1000;

    /// <inheritdoc />
    protected override string ServiceKey => "MONITOR";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "ACTIVITY_LOG_ENABLED"] = ActivityLogEnabled ? "true" : "false";
        env[prefix + "ACTIVITY_LOG_CAPACITY"] = ActivityLogCapacity.ToString(CultureInfo.InvariantCulture);
        env[prefix + "ACTIVITY_LOG_PAGE_SIZE"] = ActivityLogPageSize.ToString(CultureInfo.InvariantCulture);
    }
}
