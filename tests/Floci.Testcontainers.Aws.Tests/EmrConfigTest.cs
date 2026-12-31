using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class EmrConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new EmrConfig();

        Assert.True(config.Enabled);
        Assert.Equal("emr-7.5.0", config.DefaultReleaseLabel);
        Assert.Equal(0, config.ClusterStartupDelaySeconds);
    }

    [Fact]
    public void DefaultConfigEmitsUpstreamDefaultEnvVars()
    {
        var env = new EmrConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_EMR_ENABLED"]);
        Assert.Equal("emr-7.5.0", env["FLOCI_SERVICES_EMR_DEFAULT_RELEASE_LABEL"]);
        Assert.Equal("0", env["FLOCI_SERVICES_EMR_CLUSTER_STARTUP_DELAY_SECONDS"]);
    }

    [Fact]
    public void CustomConfigEmitsCustomEnvVars()
    {
        var env = new EmrConfig
        {
            DefaultReleaseLabel = "emr-6.15.0",
            ClusterStartupDelaySeconds = 10,
        }.BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_EMR_ENABLED"]);
        Assert.Equal("emr-6.15.0", env["FLOCI_SERVICES_EMR_DEFAULT_RELEASE_LABEL"]);
        Assert.Equal("10", env["FLOCI_SERVICES_EMR_CLUSTER_STARTUP_DELAY_SECONDS"]);
    }

    [Fact]
    public void DisabledConfigEmitsOnlyTheEnabledFlag()
    {
        var env = new EmrConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_EMR_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_DEFAULT_RELEASE_LABEL", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_CLUSTER_STARTUP_DELAY_SECONDS", env.Keys);
    }

    [Fact]
    public void DefaultEmrAwsTwoSixSettingsMatchUpstream()
    {
        var env = new EmrConfig().BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_EMR_PIG_ENABLED"]);
        Assert.Equal("https://dlcdn.apache.org/pig/pig-0.18.0/pig-0.18.0.tar.gz,https://archive.apache.org/dist/pig/pig-0.18.0/pig-0.18.0.tar.gz", env["FLOCI_SERVICES_EMR_PIG_URLS"]);
        Assert.Equal("6845adb936a3c3bcc71451765953cae4103e410ba2f6c5a47cc9becade0a434a", env["FLOCI_SERVICES_EMR_PIG_SHA256"]);
        Assert.Equal("false", env["FLOCI_SERVICES_EMR_TRINO_ENABLED"]);
        Assert.Equal("trinodb/trino:%s", env["FLOCI_SERVICES_EMR_TRINO_IMAGE"]);
        Assert.Equal("2048", env["FLOCI_SERVICES_EMR_TRINO_MEMORY_MB"]);
    }

    [Fact]
    public void CustomEmrAwsTwoSixSettingsAreEmitted()
    {
        var env = new EmrConfig
        {
            PigEnabled = true,
            PigUrls = new[] { "https://mirror.example/pig.tar.gz", "https://backup.example/pig.tar.gz" },
            PigSha256 = "abc123",
            TrinoEnabled = true,
            TrinoImage = "registry.internal/trino:%s",
            TrinoMemoryMb = 4096,
        }.BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_EMR_PIG_ENABLED"]);
        Assert.Equal("https://mirror.example/pig.tar.gz,https://backup.example/pig.tar.gz", env["FLOCI_SERVICES_EMR_PIG_URLS"]);
        Assert.Equal("abc123", env["FLOCI_SERVICES_EMR_PIG_SHA256"]);
        Assert.Equal("true", env["FLOCI_SERVICES_EMR_TRINO_ENABLED"]);
        Assert.Equal("registry.internal/trino:%s", env["FLOCI_SERVICES_EMR_TRINO_IMAGE"]);
        Assert.Equal("4096", env["FLOCI_SERVICES_EMR_TRINO_MEMORY_MB"]);
    }

    [Fact]
    public void DisabledEmrEmitsNoAwsTwoSixSettings()
    {
        var env = new EmrConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_EMR_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_PIG_ENABLED", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_PIG_SHA256", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_PIG_URLS", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_TRINO_ENABLED", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_TRINO_IMAGE", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EMR_TRINO_MEMORY_MB", env.Keys);
    }
}
