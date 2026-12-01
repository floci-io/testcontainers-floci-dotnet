using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Floci.Testcontainers.Gcp;
using Xunit;

namespace Floci.Testcontainers.Gcp.Tests;

/// <summary>
/// The control plane on an image that predates the <c>/_floci</c> contract:
/// the readiness wait sees a 404 on <c>/_floci/health</c> and the container keeps to
/// <c>/_floci-gcp</c> from then on.
/// </summary>
public sealed class ControlPlaneFallbackTest
{
    [Fact]
    public async Task APreContractImageStartsResetsAndHandsOutItsCertificate()
    {
        await using var floci = new FlociGcpBuilder(TestImages.FlociGcpPreContract).WithTls().Build();
        await floci.StartAsync();

        using var http = new HttpClient();
        var buckets = floci.GetEndpoint() + "/storage/v1/b?project=" + floci.ProjectId;
        using var created = await http.PostAsync(
            buckets, new StringContent("{\"name\":\"reset-me\"}", Encoding.UTF8, "application/json"));
        created.EnsureSuccessStatusCode();
        Assert.Contains("reset-me", await http.GetStringAsync(buckets));

        await floci.ResetAsync();

        Assert.DoesNotContain("reset-me", await http.GetStringAsync(buckets));
        Assert.Contains("BEGIN CERTIFICATE", await floci.GetTlsCertificateAsync());
    }
}
