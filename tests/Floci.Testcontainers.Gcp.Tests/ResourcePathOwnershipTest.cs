using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Gcp.Tests;

public sealed class ResourcePathOwnershipTest
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ComputeExplicitPathBelongsToCallerInEitherOrder(bool beforeConfig, bool equalPath)
    {
        const string key = "FLOCI_GCP_SERVICES_COMPUTE_IMAGE_CATALOG_PATH";
        var config = new ComputeConfig { ImageCatalog = "{}", ImageCatalogPath = "/tmp/generated-compute.json" };
        var path = equalPath ? config.ImageCatalogPath! : "/tmp/caller-compute.json";
        var builder = new FlociGcpBuilder("floci/floci-gcp:latest");
        if (beforeConfig) { builder = builder.WithEnvironment(key, path); }
        builder = builder.WithCompute(config);
        if (!beforeConfig) { builder = builder.WithEnvironment(key, path); }
        Assert.Equal(path, builder.Environments[key]);
        Assert.Empty(builder.EffectiveServiceResourceMappings);
        Assert.Single(new FlociGcpBuilder("floci/floci-gcp:latest").WithCompute(config).EffectiveServiceResourceMappings);
    }

}
