using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's REDSHIFT_DATA service.</summary>
[PublicAPI]
public sealed record RedshiftDataConfig : FlociServiceConfig
{
    /// <summary>Gets the result ttl hours setting.</summary>
    public int ResultTtlHours { get; init; } = 24;

    /// <summary>Gets the max concurrent statements setting.</summary>
    public int MaxConcurrentStatements { get; init; } = 10;

    /// <summary>Gets the queue capacity setting.</summary>
    public int QueueCapacity { get; init; } = 100;

    /// <summary>Gets the shutdown timeout seconds setting.</summary>
    public int ShutdownTimeoutSeconds { get; init; } = 10;

    /// <inheritdoc />
    protected override string ServiceKey => "REDSHIFT_DATA";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "RESULT_TTL_HOURS"] = ResultTtlHours.ToString(CultureInfo.InvariantCulture);
        env[prefix + "MAX_CONCURRENT_STATEMENTS"] = MaxConcurrentStatements.ToString(CultureInfo.InvariantCulture);
        env[prefix + "QUEUE_CAPACITY"] = QueueCapacity.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SHUTDOWN_TIMEOUT_SECONDS"] = ShutdownTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
