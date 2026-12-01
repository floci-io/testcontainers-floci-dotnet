using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Floci.Testcontainers.Az;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

/// <summary>
/// The control plane on an image that predates the <c>/_floci</c> contract:
/// health is the same path, and reset falls back to <c>/_admin/reset</c>, which answers 204.
/// </summary>
public sealed class ControlPlaneFallbackTest
{
    [Fact]
    public async Task APreContractImageStartsResetsAndHandsOutItsCertificate()
    {
        await using var floci = new FlociAzBuilder(TestImages.FlociAzPreContract).WithTls().Build();
        await floci.StartAsync();

        var blobs = new BlobServiceClient(floci.GetStorageConnectionString());
        await blobs.CreateBlobContainerAsync("reset-me");

        await floci.ResetAsync();
        await floci.ResetAsync(); // Straight to the legacy path the second time.

        var names = new List<string>();
        await foreach (var container in blobs.GetBlobContainersAsync())
        {
            names.Add(container.Name);
        }

        Assert.DoesNotContain("reset-me", names);
        Assert.Contains("BEGIN CERTIFICATE", await floci.GetTlsCertificateAsync());
    }
}
