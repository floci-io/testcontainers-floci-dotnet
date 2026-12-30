using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class DsqlConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new DsqlConfig();

        Assert.True(config.Enabled);
        Assert.Equal(DsqlBackend.Docker, config.Backend);
        Assert.Null(config.ExternalHost);
        Assert.Equal(5432, config.ExternalPort);
        Assert.Equal("postgres", config.ExternalDatabase);
        Assert.Equal("postgres", config.ExternalUsername);
        Assert.Null(config.ExternalPassword);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new DsqlConfig().BuildEnvironment();

        Assert.Equal("docker", env["FLOCI_SERVICES_DSQL_BACKEND"]);
        Assert.DoesNotContain("FLOCI_SERVICES_DSQL_EXTERNAL_HOST", env.Keys);
        Assert.Equal("5432", env["FLOCI_SERVICES_DSQL_EXTERNAL_PORT"]);
        Assert.Equal("postgres", env["FLOCI_SERVICES_DSQL_EXTERNAL_DATABASE"]);
        Assert.Equal("postgres", env["FLOCI_SERVICES_DSQL_EXTERNAL_USERNAME"]);
        Assert.DoesNotContain("FLOCI_SERVICES_DSQL_EXTERNAL_PASSWORD", env.Keys);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new DsqlConfig
        {
            Backend = DsqlBackend.External,
            ExternalHost = "db.internal",
            ExternalPort = 15432,
            ExternalDatabase = "dsql",
            ExternalUsername = "floci",
            ExternalPassword = "secret",
        }.BuildEnvironment();

        Assert.Equal("external", env["FLOCI_SERVICES_DSQL_BACKEND"]);
        Assert.Equal("db.internal", env["FLOCI_SERVICES_DSQL_EXTERNAL_HOST"]);
        Assert.Equal("15432", env["FLOCI_SERVICES_DSQL_EXTERNAL_PORT"]);
        Assert.Equal("dsql", env["FLOCI_SERVICES_DSQL_EXTERNAL_DATABASE"]);
        Assert.Equal("floci", env["FLOCI_SERVICES_DSQL_EXTERNAL_USERNAME"]);
        Assert.Equal("secret", env["FLOCI_SERVICES_DSQL_EXTERNAL_PASSWORD"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new DsqlConfig { Enabled = false, Backend = DsqlBackend.External, ExternalHost = "db.internal" }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_DSQL_ENABLED"]);
        Assert.Single(env);
    }

    [Fact]
    public void OnlyTheDockerBackendNeedsTheSocket()
    {
        Assert.True(new DsqlConfig().RequiresDockerAccess);
        Assert.False(new DsqlConfig { Backend = DsqlBackend.External }.RequiresDockerAccess);
        Assert.False(new DsqlConfig { Mock = true }.RequiresDockerAccess);
    }

    [Fact]
    public void ToStringRedactsExternalPasswordButEnvKeepsIt()
    {
        const string password = "s3cr3t-Dsql-Pa55word-7f1c";
        var config = new DsqlConfig
        {
            Backend = DsqlBackend.External,
            ExternalHost = "db.internal",
            ExternalPassword = password,
        };

        var printed = config.ToString();
        Assert.DoesNotContain(password, printed);
        Assert.Contains("ExternalPassword = ***", printed);
        Assert.Contains("ExternalHost = db.internal", printed);
        Assert.Contains("Enabled = True", printed);
        Assert.Equal(password, config.BuildEnvironment()["FLOCI_SERVICES_DSQL_EXTERNAL_PASSWORD"]);
    }

    [Fact]
    public void ToStringShowsUnsetExternalPasswordAsEmpty()
    {
        Assert.DoesNotContain("***", new DsqlConfig().ToString());
    }
}
