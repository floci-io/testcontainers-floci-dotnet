using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class ServiceSettingsParityTest
{
    [Fact]
    public void FunctionsSettingsUseSharedHostAliasesAndReplacementDropsGeneratedValues()
    {
        var configured = new FlociAzBuilder("floci/floci-az:latest")
            .WithFunctions(new FunctionsConfig { Ephemeral = true, CodePath = "/app/functions", ContainerIdleTimeoutSeconds = 71, DockerHostOverride = "docker.test" });
        var env = configured.Environments;
        Assert.Equal("true", env["FLOCI_AZ_SERVICES_FUNCTIONS_EPHEMERAL"]);
        Assert.Equal("71", env["FLOCI_AZ_SERVICES_FUNCTIONS_CONTAINER_IDLE_TIMEOUT_SECONDS"]);
        Assert.Equal("/app/functions", env["FLOCI_AZ_SERVICES_FUNCTIONS_CODE_PATH"]);
        Assert.Equal("docker.test", env["FLOCI_AZ_DOCKER_HOST_OVERRIDE"]);
        Assert.Equal("docker.test", env["FLOCI_AZ_SERVICES_FUNCTIONS_DOCKER_HOST_OVERRIDE"]);
        var disabled = configured.WithFunctions(new FunctionsConfig { Enabled = false });
        Assert.DoesNotContain("FLOCI_AZ_SERVICES_FUNCTIONS_CODE_PATH", disabled.Environments.Keys);
        Assert.DoesNotContain("FLOCI_AZ_DOCKER_HOST_OVERRIDE", disabled.Environments.Keys);
        Assert.Equal("caller", configured.WithEnvironment("FLOCI_AZ_SERVICES_FUNCTIONS_DOCKER_HOST_OVERRIDE", "caller")
            .Environments["FLOCI_AZ_DOCKER_HOST_OVERRIDE"]);
    }

    [Fact]
    public void BlobEventHubAndRedisSettingsAreWiredThroughPublicBuilders()
    {
        var env = new FlociAzBuilder("floci/floci-az:latest")
            .WithBlob(new BlobConfig { HierarchicalNamespaceAccounts = new[] { "one", "two" } })
            .WithEventHub(new EventHubConfig
            {
                DefaultNamespace = "custom", Entities = "events:8", AmqpPort = 6672, AmqpTlsPort = 6671,
                KafkaEnabled = true, KafkaPort = 10093, ArtemisImage = "registry/artemis:test",
                RedpandaImage = "registry/redpanda:test", ConsumerGroups = "group1,group2",
            })
            .WithRedis(new RedisConfig { BasePort = 16379, PortsCount = 2, DefaultImage = "valkey:test", MaxMemory = "512mb", TlsEnabled = true })
            .Environments;
        Assert.Equal("one,two", env["FLOCI_AZ_SERVICES_BLOB_HIERARCHICAL_NAMESPACE_ACCOUNTS"]);
        Assert.Equal("custom", env["FLOCI_AZ_SERVICES_EVENT_HUB_DEFAULT_NAMESPACE"]);
        Assert.Equal("events:8", env["FLOCI_AZ_SERVICES_EVENT_HUB_ENTITIES"]);
        Assert.Equal("6672", env["FLOCI_AZ_SERVICES_EVENT_HUB_AMQP_PORT"]);
        Assert.Equal("6671", env["FLOCI_AZ_SERVICES_EVENT_HUB_AMQP_TLS_PORT"]);
        Assert.Equal("true", env["FLOCI_AZ_SERVICES_EVENT_HUB_KAFKA_ENABLED"]);
        Assert.Equal("10093", env["FLOCI_AZ_SERVICES_EVENT_HUB_KAFKA_PORT"]);
        Assert.Equal("registry/artemis:test", env["FLOCI_AZ_SERVICES_EVENT_HUB_ARTEMIS_IMAGE"]);
        Assert.Equal("registry/redpanda:test", env["FLOCI_AZ_SERVICES_EVENT_HUB_REDPANDA_IMAGE"]);
        Assert.Equal("group1,group2", env["FLOCI_AZ_SERVICES_EVENT_HUB_CONSUMER_GROUPS"]);
        Assert.Equal("16380", env["FLOCI_AZ_SERVICES_REDIS_MAX_PORT"]);
        Assert.Equal("512mb", env["FLOCI_AZ_SERVICES_REDIS_MAX_MEMORY"]);
        Assert.Equal("true", env["FLOCI_AZ_SERVICES_REDIS_TLS_ENABLED"]);
        Assert.Equal("valkey:test", env["FLOCI_AZ_SERVICES_REDIS_DEFAULT_IMAGE"]);
    }
}
