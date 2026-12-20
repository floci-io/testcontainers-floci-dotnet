using System;
using System.Linq;
using System.Text;
using Xunit;

namespace Floci.Testcontainers.Gcp.Tests;

public sealed class ComputeConfigTest
{
    [Fact]
    public void IamAuthorizationAndServiceUsageSettingsMatchReferenceDefaults()
    {
        var env = new FlociGcpBuilder("floci/floci-gcp:latest")
            .WithIam(new GcpIamConfig { AuthorizationMode = GcpAuthorizationMode.Enforce, BootstrapAdminMember = "user:admin@example.test" })
            .WithServiceUsage(new ServiceUsageConfig { EnforcementEnabled = true, DefaultEnabled = new[] { "storage.googleapis.com" } })
            .Environments;
        Assert.Equal("enforce", env["FLOCI_GCP_SERVICES_IAM_AUTHORIZATION_MODE"]);
        Assert.Equal("user:admin@example.test", env["FLOCI_GCP_SERVICES_IAM_BOOTSTRAP_ADMIN_MEMBER"]);
        Assert.Equal("true", env["FLOCI_GCP_SERVICES_SERVICEUSAGE_ENFORCEMENT_ENABLED"]);
        Assert.Equal("storage.googleapis.com", env["FLOCI_GCP_SERVICES_SERVICEUSAGE_DEFAULT_ENABLED"]);
        Assert.Equal(23, new ServiceUsageConfig().DefaultEnabled.Count);
    }

    [Fact]
    public void JavaDefaultsAreMockedAndUseBoundedTimeouts()
    {
        var config = new ComputeConfig();
        var env = config.BuildEnvironment();
        Assert.True(config.Mock);
        Assert.False(config.RequiresDockerAccess);
        Assert.Equal("50", env["FLOCI_GCP_SERVICES_COMPUTE_OPERATION_DELAY_MS"]);
        Assert.Equal("debian:12", env["FLOCI_GCP_SERVICES_COMPUTE_DEFAULT_IMAGE"]);
        Assert.Equal("300s", env["FLOCI_GCP_SERVICES_COMPUTE_LAUNCH_TIMEOUT"]);
        Assert.Equal("1800s", env["FLOCI_GCP_SERVICES_COMPUTE_STARTUP_SCRIPT_TIMEOUT"]);
        Assert.Equal("90s", env["FLOCI_GCP_SERVICES_COMPUTE_SHUTDOWN_SCRIPT_TIMEOUT"]);
    }

    [Fact]
    public void PublicBuilderAppliesNonDefaultSettingsAndHonorsExplicitOverrides()
    {
        var builder = new FlociGcpBuilder("floci/floci-gcp:latest")
            .WithCompute(new ComputeConfig
            {
                Mock = false, Regions = new[] { "europe-west1", "us-west1" },
                OperationDelayMs = 17, DefaultImage = "alpine:3.21", DockerNetwork = "compute-net",
                InstanceResourceLimits = false, AllowPrivilegedContainers = true,
                ReconcileContainersOnStartup = false, LaunchTimeout = TimeSpan.FromMilliseconds(1500),
                StartupScriptTimeout = TimeSpan.FromSeconds(19), ShutdownScriptTimeout = TimeSpan.FromSeconds(21),
                MetadataServerEnabled = false, MetadataServerDefaultWaitTimeout = TimeSpan.FromSeconds(23),
                ImageCatalogPath = "/etc/catalog.json",
            });
        var env = builder.Environments;
        Assert.Equal("false", env["FLOCI_GCP_SERVICES_COMPUTE_MOCK"]);
        Assert.Equal("europe-west1,us-west1", env["FLOCI_GCP_SERVICES_COMPUTE_REGIONS"]);
        Assert.Equal("17", env["FLOCI_GCP_SERVICES_COMPUTE_OPERATION_DELAY_MS"]);
        Assert.Equal("alpine:3.21", env["FLOCI_GCP_SERVICES_COMPUTE_DEFAULT_IMAGE"]);
        Assert.Equal("compute-net", env["FLOCI_GCP_SERVICES_COMPUTE_DOCKER_NETWORK"]);
        Assert.Equal("1500ms", env["FLOCI_GCP_SERVICES_COMPUTE_LAUNCH_TIMEOUT"]);
        Assert.Equal("19s", env["FLOCI_GCP_SERVICES_COMPUTE_STARTUP_SCRIPT_TIMEOUT"]);
        Assert.Equal("21s", env["FLOCI_GCP_SERVICES_COMPUTE_SHUTDOWN_SCRIPT_TIMEOUT"]);
        Assert.Equal("23s", env["FLOCI_GCP_SERVICES_COMPUTE_METADATA_SERVER_DEFAULT_WAIT_TIMEOUT"]);
        Assert.Equal("false", env["FLOCI_GCP_SERVICES_COMPUTE_METADATA_SERVER_ENABLED"]);
        Assert.Equal("false", env["FLOCI_GCP_SERVICES_COMPUTE_INSTANCE_RESOURCE_LIMITS"]);
        Assert.Equal("true", env["FLOCI_GCP_SERVICES_COMPUTE_ALLOW_PRIVILEGED_CONTAINERS"]);
        Assert.Equal("false", env["FLOCI_GCP_SERVICES_COMPUTE_RECONCILE_CONTAINERS_ON_STARTUP"]);
        Assert.Equal("/etc/catalog.json", env["FLOCI_GCP_SERVICES_COMPUTE_IMAGE_CATALOG_PATH"]);
        Assert.Equal("true", builder.WithEnvironment("FLOCI_GCP_SERVICES_COMPUTE_MOCK", "true")
            .Environments["FLOCI_GCP_SERVICES_COMPUTE_MOCK"]);
    }

    [Fact]
    public void RealComputeAloneRequiresTheSocketAndRawMockOverrideIsHonored()
    {
        var builder = new FlociGcpBuilder("floci/floci-gcp:latest")
            .WithBigQuery(new BigQueryConfig { Enabled = false })
            .WithCloudRun(new CloudRunConfig { Enabled = false })
            .WithCloudSql(new CloudSqlConfig { Enabled = false })
            .WithGke(new GkeConfig { Enabled = false })
            .WithKafka(new KafkaConfig { Enabled = false });
        Assert.Null(builder.DockerSocketMount());
        var real = builder.WithCompute(new ComputeConfig { Mock = false });
        Assert.Equal(FlociHost.HostDockerSocket(), real.DockerSocketMount());
        Assert.Null(real.WithEnvironment("FLOCI_GCP_SERVICES_COMPUTE_MOCK", "true").DockerSocketMount());
        Assert.Null(real.WithCompute(new ComputeConfig { Enabled = false }).DockerSocketMount());
    }

    [Fact]
    public void InlineCatalogUsesTheSamePathAndDropsFilesWhenReplacedOrDisabled()
    {
        var config = new ComputeConfig { ImageCatalog = "{\"custom\":true}" };
        var files = FlociServiceConfigs.Empty.With(config);
        var mapping = Assert.Single(files.ResourceMappings);
        Assert.Equal(config.BuildEnvironment()["FLOCI_GCP_SERVICES_COMPUTE_IMAGE_CATALOG_PATH"], mapping.Key);
        Assert.Equal(config.ImageCatalog, Encoding.UTF8.GetString(mapping.Value));
        Assert.Empty(files.With(new ComputeConfig()).ResourceMappings);
        Assert.Empty(files.With(config with { Enabled = false }).ResourceMappings);
        var custom = config with { ImageCatalogPath = "/etc/images.json" };
        Assert.Equal("/etc/images.json", Assert.Single(custom.ResourceMappings).Key);
    }
}
