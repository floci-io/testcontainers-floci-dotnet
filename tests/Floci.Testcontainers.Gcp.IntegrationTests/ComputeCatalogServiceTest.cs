using System.Text;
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
}
