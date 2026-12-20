using System.Linq;
using System.Text;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class NestedSettingsParityTest
{
    [Fact]
    public void InlineFilesFollowSurvivingEnabledConfigurations()
    {
        var entra = new EntraConfig { Seed = "{}", SeedFile = "/tmp/entra-test.json" };
        var bus = new ServiceBusConfig { Topology = "{}", TopologyFile = "/tmp/bus-test.json" };
        var configs = FlociServiceConfigs.Empty.With(entra).With(bus);
        Assert.Equal(new[] { "/tmp/bus-test.json", "/tmp/entra-test.json" }, configs.ResourceMappings.Select(file => file.Key).OrderBy(key => key));
        Assert.All(configs.ResourceMappings, mapping => Assert.Equal("{}", Encoding.UTF8.GetString(mapping.Value)));
        Assert.Single(configs.With(entra with { Enabled = false }).ResourceMappings);
        Assert.Empty(configs.With(entra with { Enabled = false }).With(new ServiceBusConfig()).ResourceMappings);
        Assert.Equal("/tmp/entra-test.json", new FlociAzBuilder("floci/floci-az:latest").WithEntra(entra).Environments["FLOCI_AZ_SERVICES_ENTRA_SEED_FILE"]);
        Assert.Equal("/tmp/bus-test.json", new FlociAzBuilder("floci/floci-az:latest").WithServiceBus(bus).Environments["FLOCI_AZ_SERVICES_SERVICE_BUS_TOPOLOGY_FILE"]);
    }

    [Fact]
    public void DetailedCosmosSettingsPreserveOldSwitchesAndConfigureEngineImageAndPort()
    {
        var config = new CosmosConfig
        {
            MongoDb = true,
            MongoDbSettings = new CosmosApiConfig { Enabled = false },
            PostgreSqlSettings = new CosmosApiConfig { Enabled = true, Image = "postgres:test", Port = 15432 },
            DefaultApi = "postgresql",
        };
        Assert.True(config.RequiresDockerAccess);
        var builder = new FlociAzBuilder("floci/floci-az:latest").WithCosmos(config);
        Assert.Equal("false", builder.Environments["FLOCI_AZ_SERVICES_COSMOS_ENGINES_MONGODB_ENABLED"]);
        Assert.Equal("true", builder.Environments["FLOCI_AZ_SERVICES_COSMOS_ENGINES_POSTGRESQL_ENABLED"]);
        Assert.Equal("postgres:test", builder.Environments["FLOCI_AZ_SERVICES_COSMOS_ENGINES_POSTGRESQL_IMAGE"]);
        Assert.Equal("15432", builder.Environments["FLOCI_AZ_SERVICES_COSMOS_ENGINES_POSTGRESQL_PORT"]);
        Assert.Equal("postgresql", builder.Environments["FLOCI_AZ_SERVICES_COSMOS_ENGINES_DEFAULT_API"]);
        Assert.False((config with { EngineStartup = "disabled" }).RequiresDockerAccess);
        Assert.False((config with { Mocked = true }).RequiresDockerAccess);
        Assert.DoesNotContain("FLOCI_AZ_SERVICES_COSMOS_ENGINES_POSTGRESQL_IMAGE", builder.WithCosmos(new CosmosConfig()).Environments.Keys);
    }
}
