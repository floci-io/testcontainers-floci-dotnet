using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class IamConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new IamConfig();

        Assert.True(config.Enabled);
        Assert.False(config.EnforcementEnabled);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new IamConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_IAM_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_IAM_ENFORCEMENT_ENABLED"]);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new IamConfig
        {
            EnforcementEnabled = true,
        }.BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_IAM_ENABLED"]);
        Assert.Equal("true", env["FLOCI_SERVICES_IAM_ENFORCEMENT_ENABLED"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new IamConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_IAM_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_IAM_ENFORCEMENT_ENABLED", env.Keys);
    }

    [Fact]
    public void DefaultIamAwsTwoSixSettingsMatchUpstream()
    {
        var env = new IamConfig().BuildEnvironment();

        Assert.Equal("floci", env["FLOCI_SERVICES_IAM_SEED_DEPLOYER_ACCESS_KEY_ID"]);
        Assert.DoesNotContain("FLOCI_SERVICES_IAM_PARTNER_PERMISSION_BOUNDARIES_PATH", env.Keys);
    }

    [Fact]
    public void CustomIamAwsTwoSixSettingsAreEmitted()
    {
        var env = new IamConfig
        {
            SeedDeployerAccessKeyId = "AKIADEPLOYER0000000001",
            PartnerPermissionBoundariesPath = "/etc/floci/partner-boundaries.json",
        }.BuildEnvironment();

        Assert.Equal("AKIADEPLOYER0000000001", env["FLOCI_SERVICES_IAM_SEED_DEPLOYER_ACCESS_KEY_ID"]);
        Assert.Equal("/etc/floci/partner-boundaries.json", env["FLOCI_SERVICES_IAM_PARTNER_PERMISSION_BOUNDARIES_PATH"]);
    }

    [Fact]
    public void DisabledIamEmitsNoAwsTwoSixSettings()
    {
        var env = new IamConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_IAM_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_IAM_PARTNER_PERMISSION_BOUNDARIES_PATH", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_IAM_SEED_DEPLOYER_ACCESS_KEY_ID", env.Keys);
    }
}
