using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class GlueConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new GlueConfig();

        Assert.True(config.Enabled);
    }

    [Fact]
    public void DefaultConfigEmitsEnabledFlag()
    {
        var env = new GlueConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_GLUE_ENABLED"]);
    }

    [Fact]
    public void DisabledConfigEmitsDisabledFlag()
    {
        var env = new GlueConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_GLUE_ENABLED"]);
        var key = Assert.Single(env.Keys);
        Assert.Equal("FLOCI_SERVICES_GLUE_ENABLED", key);
    }

    [Fact]
    public void DefaultGlueAwsTwoSixSettingsMatchUpstream()
    {
        var env = new GlueConfig().BuildEnvironment();

        Assert.Equal("immediate", env["FLOCI_SERVICES_GLUE_RUNNER_MODE"]);
        Assert.Equal("public.ecr.aws/glue/aws-glue-libs:5", env["FLOCI_SERVICES_GLUE_IMAGE"]);
        Assert.DoesNotContain("FLOCI_SERVICES_GLUE_DOCKER_NETWORK", env.Keys);
    }

    [Fact]
    public void CustomGlueAwsTwoSixSettingsAreEmitted()
    {
        var env = new GlueConfig
        {
            RunnerMode = "docker",
            Image = "registry.internal/glue:5",
            DockerNetwork = "glue-net",
        }.BuildEnvironment();

        Assert.Equal("docker", env["FLOCI_SERVICES_GLUE_RUNNER_MODE"]);
        Assert.Equal("registry.internal/glue:5", env["FLOCI_SERVICES_GLUE_IMAGE"]);
        Assert.Equal("glue-net", env["FLOCI_SERVICES_GLUE_DOCKER_NETWORK"]);
    }

    [Fact]
    public void DisabledGlueEmitsNoAwsTwoSixSettings()
    {
        var env = new GlueConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_GLUE_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_GLUE_DOCKER_NETWORK", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_GLUE_IMAGE", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_GLUE_RUNNER_MODE", env.Keys);
    }
}
