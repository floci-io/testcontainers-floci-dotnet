using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class ResourcePathOwnershipTest
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void EntraExplicitPathBelongsToCallerInEitherOrder(bool beforeConfig, bool equalPath)
    {
        const string key = "FLOCI_AZ_SERVICES_ENTRA_SEED_FILE";
        var config = new EntraConfig { Seed = "{}", SeedFile = "/tmp/generated-entra.json" };
        var path = equalPath ? config.SeedFile! : "/tmp/caller-entra.json";
        var builder = new FlociAzBuilder("floci/floci-az:latest");
        if (beforeConfig) { builder = builder.WithEnvironment(key, path); }
        builder = builder.WithEntra(config);
        if (!beforeConfig) { builder = builder.WithEnvironment(key, path); }
        Assert.Equal(path, builder.Environments[key]);
        Assert.Empty(builder.EffectiveServiceResourceMappings);
        Assert.Single(new FlociAzBuilder("floci/floci-az:latest").WithEntra(config).EffectiveServiceResourceMappings);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ServiceBusExplicitPathBelongsToCallerInEitherOrder(bool beforeConfig, bool equalPath)
    {
        const string key = "FLOCI_AZ_SERVICES_SERVICE_BUS_TOPOLOGY_FILE";
        var config = new ServiceBusConfig { Topology = "{}", TopologyFile = "/tmp/generated-servicebus.json" };
        var path = equalPath ? config.TopologyFile! : "/tmp/caller-servicebus.json";
        var builder = new FlociAzBuilder("floci/floci-az:latest");
        if (beforeConfig) { builder = builder.WithEnvironment(key, path); }
        builder = builder.WithServiceBus(config);
        if (!beforeConfig) { builder = builder.WithEnvironment(key, path); }
        Assert.Equal(path, builder.Environments[key]);
        Assert.Empty(builder.EffectiveServiceResourceMappings);
        Assert.Single(new FlociAzBuilder("floci/floci-az:latest").WithServiceBus(config).EffectiveServiceResourceMappings);
    }

}
