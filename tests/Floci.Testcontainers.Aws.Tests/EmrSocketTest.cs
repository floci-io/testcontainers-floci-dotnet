using System.Collections.Generic;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class EmrSocketTest
{
    [Theory]
    [InlineData("EMR", null, false)]
    [InlineData("EMR", "immediate", false)]
    [InlineData("EMR", "docker", true)]
    [InlineData("EMR", "DoCkEr", true)]
    [InlineData("EMR", "container", false)]
    [InlineData("EMR", "", false)]
    [InlineData("EMRSERVERLESS", null, false)]
    [InlineData("EMRSERVERLESS", "immediate", false)]
    [InlineData("EMRSERVERLESS", "docker", true)]
    [InlineData("EMRSERVERLESS", "DOCKER", true)]
    [InlineData("EMRSERVERLESS", "container", false)]
    [InlineData("EMRCONTAINERS", null, false)]
    [InlineData("EMRCONTAINERS", "immediate", false)]
    [InlineData("EMRCONTAINERS", "docker", true)]
    [InlineData("EMRCONTAINERS", "Docker", true)]
    [InlineData("GLUE", null, false)]
    [InlineData("GLUE", "immediate", false)]
    [InlineData("GLUE", "docker", true)]
    public void OnlyEnabledDockerRunnersNeedTheSocket(string token, string? mode, bool required)
    {
        var env = new Dictionary<string, string>();
        foreach (var service in AwsCloud.Descriptor.SocketServices)
        {
            env[AwsCloud.Descriptor.ServiceEnv(service.Token, "ENABLED")] = "false";
        }

        env[AwsCloud.Descriptor.ServiceEnv(token, "ENABLED")] = "true";
        if (mode is not null)
        {
            env[AwsCloud.Descriptor.ServiceEnv(token, "RUNNER_MODE")] = mode;
        }

        Assert.Equal(required, AwsCloud.Descriptor.DockerSocketRequired(env));
        env[AwsCloud.Descriptor.ServiceEnv(token, "ENABLED")] = "false";
        Assert.False(AwsCloud.Descriptor.DockerSocketRequired(env));
    }
}
