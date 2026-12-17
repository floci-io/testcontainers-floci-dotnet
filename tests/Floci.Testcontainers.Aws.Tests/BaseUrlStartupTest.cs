using Docker.DotNet.Models;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class BaseUrlStartupTest
{
    [Theory]
    [InlineData("FLOCI_BASE_URL=http://caller:4566")]
    [InlineData("FLOCI_BASE_URL=")]
    [InlineData("FLOCI_HOSTNAME=caller")]
    public void FinalDockerEnvironmentOptsOut(string variable)
    {
        var startup = new FlociBaseUrlStartup(new FlociConfiguration());
        var parameters = new CreateContainerParameters
        {
            Entrypoint = new[] { "/bin/floci" },
            Cmd = new[] { "--serve" },
            Env = new[] { variable },
        };
        startup.Prepare(parameters);
        Assert.False(startup.Wrapped);
        Assert.Equal(new[] { "/bin/floci" }, parameters.Entrypoint);
        Assert.Equal(new[] { "--serve" }, parameters.Cmd);
    }

    [Fact]
    public void ExplicitEntrypointDoesNotInheritImageCommand()
    {
        var startup = new FlociBaseUrlStartup(new FlociConfiguration());
        var parameters = new CreateContainerParameters { Entrypoint = new[] { "/bin/custom" } };
        startup.Prepare(parameters);
        Assert.True(startup.Wrapped);
        Assert.Equal(new[] { "/bin/sh" }, parameters.Entrypoint);
    }

    [Fact]
    public void ScriptPreservesArgumentBoundariesAndExecsTheEmulator()
    {
        Assert.Equal("#!/bin/sh\nexport FLOCI_BASE_URL='http://host:32768'\nexec '/bin/floci' '--flag=a b' 'it'\"'\"'s'\n",
            FlociBaseUrlStartup.StartScript("http://host:32768", new[] { "/bin/floci", "--flag=a b", "it's" }));
    }

    [Fact]
    public void ReuseLeavesTheOriginalCommandIntact()
    {
        var configuration = new FlociConfiguration(new DotNet.Testcontainers.Configurations.ResourceConfiguration<CreateContainerParameters>(reuse: true));
        var startup = new FlociBaseUrlStartup(configuration);
        var parameters = new CreateContainerParameters { Entrypoint = new[] { "/bin/floci" } };
        startup.Prepare(parameters);
        Assert.False(startup.Wrapped);
        Assert.Equal(new[] { "/bin/floci" }, parameters.Entrypoint);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExplicitlyClearedEntrypointDoesNotInspectOrRestoreImageCommand(bool emptySentinel)
    {
        var startup = new FlociBaseUrlStartup(new FlociConfiguration());
        var parameters = new CreateContainerParameters
        {
            Entrypoint = emptySentinel ? new[] { string.Empty } : System.Array.Empty<string>(),
            Cmd = new[] { "/bin/sh", "-c", "echo cleared" },
        };
        startup.Prepare(parameters);
        Assert.True(startup.Wrapped);
        Assert.Equal(new[] { "/bin/sh" }, parameters.Entrypoint);
    }
}
