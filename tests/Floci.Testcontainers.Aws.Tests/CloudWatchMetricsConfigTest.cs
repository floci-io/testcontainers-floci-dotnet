using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class CloudWatchMetricsConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new CloudWatchMetricsConfig();

        Assert.True(config.Enabled);
    }

    [Fact]
    public void DefaultConfigEmitsEnabledFlag()
    {
        var env = new CloudWatchMetricsConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_CLOUDWATCHMETRICS_ENABLED"]);
    }

    [Fact]
    public void DisabledConfigEmitsDisabledFlag()
    {
        var env = new CloudWatchMetricsConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_CLOUDWATCHMETRICS_ENABLED"]);
        var key = Assert.Single(env.Keys);
        Assert.Equal("FLOCI_SERVICES_CLOUDWATCHMETRICS_ENABLED", key);
    }

    [Fact]
    public void DefaultCloudWatchMetricsAwsTwoSixSettingsMatchUpstream()
    {
        var env = new CloudWatchMetricsConfig().BuildEnvironment();

        Assert.Equal("100000", env["FLOCI_SERVICES_CLOUDWATCHMETRICS_MAX_STORED_DATAPOINTS"]);
    }

    [Fact]
    public void CustomCloudWatchMetricsAwsTwoSixSettingsAreEmitted()
    {
        var env = new CloudWatchMetricsConfig
        {
            MaxStoredDatapoints = 5000,
        }.BuildEnvironment();

        Assert.Equal("5000", env["FLOCI_SERVICES_CLOUDWATCHMETRICS_MAX_STORED_DATAPOINTS"]);
    }

    [Fact]
    public void DisabledCloudWatchMetricsEmitsNoAwsTwoSixSettings()
    {
        var env = new CloudWatchMetricsConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_CLOUDWATCHMETRICS_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_CLOUDWATCHMETRICS_MAX_STORED_DATAPOINTS", env.Keys);
    }
}
