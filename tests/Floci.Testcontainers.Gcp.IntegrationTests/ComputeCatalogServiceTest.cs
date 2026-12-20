using System.Text;
using DotNet.Testcontainers.Builders;
using System.Threading.Tasks;
using Floci.Testcontainers.Gcp;
using Xunit;

namespace Floci.Testcontainers.Gcp.Tests;

public sealed class ComputeCatalogServiceTest
{
    [Fact]
    public async Task CopiesTheInlineCatalogToTheConfiguredPathBeforeStartup()
    {
        const string path = "/tmp/service-parity-images.json";
        const string catalog = "{}";
        await using var floci = new FlociGcpBuilder(TestImages.FlociGcp)
            .WithCompute(new ComputeConfig { Mock = true, ImageCatalog = catalog, ImageCatalogPath = path })
            .Build();
        await floci.StartAsync();
        Assert.Equal(catalog, Encoding.UTF8.GetString(await floci.ReadFileAsync(path)));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ExplicitCallerDestinationKeepsTheCallerSuppliedFile(bool samePath)
    {
        const string generatedPath = "/tmp/generated-catalog.json";
        var callerPath = samePath ? generatedPath : "/tmp/caller-catalog.json";
        await using var floci = new FlociGcpBuilder(TestImages.FlociGcp)
            .WithResourceMapping(Encoding.UTF8.GetBytes("{}"), FilePath.Of(callerPath))
            .WithEnvironment("FLOCI_GCP_SERVICES_COMPUTE_IMAGE_CATALOG_PATH", callerPath)
            .WithCompute(new ComputeConfig { Mock = true, ImageCatalog = "{ }", ImageCatalogPath = generatedPath })
            .Build();
        await floci.StartAsync();
        Assert.Equal("{}", Encoding.UTF8.GetString(await floci.ReadFileAsync(callerPath)));
    }
}
