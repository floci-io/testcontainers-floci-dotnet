using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's CloudWatch Metrics emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithCloudWatchMetrics(CloudWatchMetricsConfig)" />:
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithCloudWatchMetrics(new CloudWatchMetricsConfig())
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record CloudWatchMetricsConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets the upper bound on the datapoints kept per account in each namespace a service
    /// publishes by itself, such as <c>AWS/SQS</c>; <c>0</c> or less for no bound.
    /// Defaults to <c>100000</c>.
    /// </summary>
    public int MaxStoredDatapoints { get; init; } = 100000;

    /// <inheritdoc />
    protected override string ServiceKey => "CLOUDWATCHMETRICS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MAX_STORED_DATAPOINTS"] = MaxStoredDatapoints.ToString(CultureInfo.InvariantCulture);
    }
}
