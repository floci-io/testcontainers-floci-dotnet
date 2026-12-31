using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class S3ConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new S3Config();

        Assert.True(config.Enabled);
        Assert.Equal(3600, config.PresignExpirySeconds);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new S3Config().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_S3_ENABLED"]);
        Assert.Equal("3600", env["FLOCI_SERVICES_S3_DEFAULT_PRESIGN_EXPIRY_SECONDS"]);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new S3Config
        {
            PresignExpirySeconds = 7200,
        }.BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_S3_ENABLED"]);
        Assert.Equal("7200", env["FLOCI_SERVICES_S3_DEFAULT_PRESIGN_EXPIRY_SECONDS"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new S3Config { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_S3_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_S3_DEFAULT_PRESIGN_EXPIRY_SECONDS", env.Keys);
    }

    [Fact]
    public void DefaultS3AwsTwoSixSettingsMatchUpstream()
    {
        var env = new S3Config().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_S3_REGION_REDIRECT"]);
    }

    [Fact]
    public void CustomS3AwsTwoSixSettingsAreEmitted()
    {
        var env = new S3Config
        {
            RegionRedirect = false,
        }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_S3_REGION_REDIRECT"]);
    }

    [Fact]
    public void DisabledS3EmitsNoAwsTwoSixSettings()
    {
        var env = new S3Config { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_S3_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_S3_REGION_REDIRECT", env.Keys);
    }
}
