using System;
using System.Linq;
using System.Threading.Tasks;
using Floci.Testcontainers.Oci;
using Oci.ObjectstorageService.Models;
using Oci.ObjectstorageService.Requests;
using Xunit;

namespace Floci.Testcontainers.Oci.Tests;

/// <summary>
/// The control plane on an image that predates the <c>/_floci</c> contract:
/// the readiness wait sees a 404 on <c>/_floci/health</c> and the container keeps to
/// <c>/_floci-oci</c> from then on. Those images have no certificate endpoint.
/// </summary>
public sealed class ControlPlaneFallbackTest
{
    [Fact]
    public async Task APreContractImageStartsResetsAndReportsNoCertificate()
    {
        await using var floci = new FlociOciBuilder(TestImages.FlociOciPreContract)
            .WithEnvironment(OciCloud.Descriptor.TlsEnabledEnv, "true")
            .Build();
        await floci.StartAsync();

        using var client = OciSdk.ObjectStorage(floci);
        await client.CreateBucket(new CreateBucketRequest
        {
            NamespaceName = floci.Namespace,
            CreateBucketDetails = new CreateBucketDetails { Name = "reset-me", CompartmentId = floci.TenancyId },
        });

        await floci.ResetAsync();

        var buckets = await client.ListBuckets(new ListBucketsRequest
        {
            NamespaceName = floci.Namespace,
            CompartmentId = floci.TenancyId,
        });
        Assert.DoesNotContain("reset-me", buckets.Items.Select(bucket => bucket.Name));

        var unavailable = await Assert.ThrowsAsync<InvalidOperationException>(() => floci.GetTlsCertificateAsync());
        Assert.Contains("not available", unavailable.Message);
    }
}
