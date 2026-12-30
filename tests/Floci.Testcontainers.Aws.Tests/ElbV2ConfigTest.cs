using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class ElbV2ConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new ElbV2Config();

        Assert.True(config.Enabled);
        Assert.False(config.Mock);
        Assert.Empty(config.ListenerPorts);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new ElbV2Config().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_ELBV2_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_ELBV2_MOCK"]);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new ElbV2Config { Mock = true }.BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_ELBV2_ENABLED"]);
        Assert.Equal("true", env["FLOCI_SERVICES_ELBV2_MOCK"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new ElbV2Config { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_ELBV2_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_ELBV2_MOCK", env.Keys);
    }

    [Fact]
    public void ListenerPortsArePublishedAsFixedHostPorts()
    {
        var config = new ElbV2Config { ListenerPorts = new[] { 8085, 8086 } };

        Assert.Equal(new[] { 8085, 8086 }, config.FixedHostPorts);
    }

    [Fact]
    public void NoListenerPortsMeansNoFixedHostPorts()
    {
        Assert.Empty(new ElbV2Config().FixedHostPorts);
    }

    [Fact]
    public void DefaultElbV2AwsTwoSixSettingsMatchUpstream()
    {
        var env = new ElbV2Config().BuildEnvironment();

        Assert.Equal("aws", env["FLOCI_SERVICES_ELBV2_ALB_ZONE_RULE"]);
    }

    [Fact]
    public void CustomElbV2AwsTwoSixSettingsAreEmitted()
    {
        var env = new ElbV2Config
        {
            AlbZoneRule = ElbV2AlbZoneRule.AllowSingleZone,
        }.BuildEnvironment();

        Assert.Equal("allow-single-zone", env["FLOCI_SERVICES_ELBV2_ALB_ZONE_RULE"]);
    }

    [Fact]
    public void DisabledElbV2EmitsNoAwsTwoSixSettings()
    {
        var env = new ElbV2Config { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_ELBV2_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_ELBV2_ALB_ZONE_RULE", env.Keys);
    }
}
