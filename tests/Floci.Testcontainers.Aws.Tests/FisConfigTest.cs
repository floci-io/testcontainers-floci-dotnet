using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class FisConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new FisConfig();

        Assert.True(config.Enabled);
        Assert.False(config.InjectApiAnyService);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new FisConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_FIS_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_FIS_INJECT_API_ANY_SERVICE"]);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new FisConfig { InjectApiAnyService = true }.BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_FIS_INJECT_API_ANY_SERVICE"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new FisConfig { Enabled = false, InjectApiAnyService = true }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_FIS_ENABLED"]);
        Assert.Single(env);
    }

    [Fact]
    public void DisabledOverrideFlowsThroughPublicBuilder()
    {
        var builder = new FlociBuilder("floci/floci:latest").WithFis(new FisConfig { Enabled = false });

        Assert.Equal("false", builder.Environments["FLOCI_SERVICES_FIS_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_FIS_INJECT_API_ANY_SERVICE", builder.Environments.Keys);
    }
}
