using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class SesV2ConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new SesV2Config();
        Assert.True(config.Enabled);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new SesV2Config().BuildEnvironment();
        Assert.Equal("true", env["FLOCI_SERVICES_SES_ENABLED"]);
        Assert.Single(env); // only the ENABLED key
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new SesV2Config { Enabled = false }.BuildEnvironment();
        Assert.Equal("false", env["FLOCI_SERVICES_SES_ENABLED"]);
        Assert.Single(env);
    }
    [Fact]
    public void BothSesProtocolsShareTheSameServiceAndLastConfigWins()
    {
        var builder = new FlociBuilder("floci/floci:latest")
            .WithSes(new SesConfig { Enabled = false })
            .WithSesV2(new SesV2Config());
        Assert.Equal("true", builder.Environments["FLOCI_SERVICES_SES_ENABLED"]);
        Assert.Equal("false", builder.WithSes(new SesConfig { Enabled = false }).Environments["FLOCI_SERVICES_SES_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_SES_V2_ENABLED", builder.Environments.Keys);
    }
    [Fact]
    public void SesV2TogglesPreservePreviouslyConfiguredSmtpSettings()
    {
        var builder = new FlociBuilder("floci/floci:latest")
            .WithSes(new SesConfig { SmtpHost = "relay.test", SmtpPort = 2525 })
            .WithSesV2(new SesV2Config { Enabled = false });
        Assert.Equal("false", builder.Environments["FLOCI_SERVICES_SES_ENABLED"]);
        builder = builder.WithSesV2(new SesV2Config());
        Assert.Equal("relay.test", builder.Environments["FLOCI_SERVICES_SES_SMTP_HOST"]);
        Assert.Equal("2525", builder.Environments["FLOCI_SERVICES_SES_SMTP_PORT"]);
        var reverse = new FlociBuilder("floci/floci:latest").WithSesV2(new SesV2Config { Enabled = false })
            .WithSes(new SesConfig { Enabled = false, SmtpHost = "reverse.test" }).WithSesV2(new SesV2Config());
        Assert.Equal("reverse.test", reverse.Environments["FLOCI_SERVICES_SES_SMTP_HOST"]);
    }
}
