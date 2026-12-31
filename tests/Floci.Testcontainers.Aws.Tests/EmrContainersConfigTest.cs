using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class EmrContainersConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new EmrContainersConfig();

        Assert.True(config.Enabled);
        Assert.Equal(0, config.JobRunDurationSeconds);
        Assert.Equal("immediate", config.RunnerMode);
        Assert.Null(config.DockerNetwork);
        Assert.Null(config.ImageTemplate);
        Assert.Null(config.GatewayImageTemplate);
        Assert.True(config.ReconcileContainersOnStartup);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new EmrContainersConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_EMRCONTAINERS_ENABLED"]);
        Assert.Equal("0", env["FLOCI_SERVICES_EMRCONTAINERS_JOB_RUN_DURATION_SECONDS"]);
        Assert.Equal("immediate", env["FLOCI_SERVICES_EMRCONTAINERS_RUNNER_MODE"]);
        Assert.DoesNotContain("FLOCI_SERVICES_EMRCONTAINERS_DOCKER_NETWORK", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMRCONTAINERS_IMAGE_TEMPLATE", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMRCONTAINERS_GATEWAY_IMAGE_TEMPLATE", env.Keys);
        Assert.Equal("true", env["FLOCI_SERVICES_EMRCONTAINERS_RECONCILE_CONTAINERS_ON_STARTUP"]);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new EmrContainersConfig
        {
            JobRunDurationSeconds = 5,
            RunnerMode = "docker",
            DockerNetwork = "my-emr-network",
            ImageTemplate = "registry.internal/emr-on-eks/spark/%s",
            GatewayImageTemplate = "registry.internal/emr-on-eks/notebook-spark/%s",
            ReconcileContainersOnStartup = false,
        }.BuildEnvironment();

        Assert.Equal("5", env["FLOCI_SERVICES_EMRCONTAINERS_JOB_RUN_DURATION_SECONDS"]);
        Assert.Equal("docker", env["FLOCI_SERVICES_EMRCONTAINERS_RUNNER_MODE"]);
        Assert.Equal("my-emr-network", env["FLOCI_SERVICES_EMRCONTAINERS_DOCKER_NETWORK"]);
        Assert.Equal("registry.internal/emr-on-eks/spark/%s", env["FLOCI_SERVICES_EMRCONTAINERS_IMAGE_TEMPLATE"]);
        Assert.Equal("registry.internal/emr-on-eks/notebook-spark/%s", env["FLOCI_SERVICES_EMRCONTAINERS_GATEWAY_IMAGE_TEMPLATE"]);
        Assert.Equal("false", env["FLOCI_SERVICES_EMRCONTAINERS_RECONCILE_CONTAINERS_ON_STARTUP"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new EmrContainersConfig { Enabled = false, RunnerMode = "docker", DockerNetwork = "my-emr-network" }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_EMRCONTAINERS_ENABLED"]);
        Assert.Single(env);
    }

    [Fact]
    public void RequiresDockerSocketOnlyInDockerRunnerMode()
    {
        Assert.False(new EmrContainersConfig().RequiresDockerAccess);
        Assert.True(new EmrContainersConfig { RunnerMode = "docker" }.RequiresDockerAccess);

        var docker = Docker(new EmrContainersConfig { RunnerMode = "docker" });
        Assert.True(AwsCloud.Descriptor.DockerSocketRequired(docker));
        var disabled = Docker(new EmrContainersConfig { RunnerMode = "docker", Enabled = false });
        Assert.False(AwsCloud.Descriptor.DockerSocketRequired(disabled));
    }

    private static System.Collections.Generic.Dictionary<string, string> Docker(EmrContainersConfig config)
    {
        var env = new System.Collections.Generic.Dictionary<string, string>();
        foreach (var service in AwsCloud.Descriptor.SocketServices)
        {
            env[AwsCloud.Descriptor.ServiceEnv(service.Token, "ENABLED")] = "false";
        }
        foreach (var pair in config.BuildEnvironment())
        {
            env[pair.Key] = pair.Value;
        }
        return env;
    }
}
