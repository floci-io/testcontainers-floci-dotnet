using System;
using System.Threading.Tasks;
using Floci.Testcontainers.Gcp;
using Google.Apis.Cloudbilling.v1;
using Google.Apis.Cloudbilling.v1.Data;
using Google.Apis.Services;
using Xunit;

namespace Floci.Testcontainers.Gcp.Tests;

public sealed class CloudBillingServiceTest
{
    [Fact]
    public async Task LinksProjectToBillingAccountThroughTheSdk()
    {
        var project = "billing-" + Guid.NewGuid().ToString("N").Substring(0, 10);
        await using var floci = new FlociGcpBuilder(TestImages.FlociGcp)
            .WithProjectId(project).WithCloudBilling(new CloudBillingConfig()).Build();
        await floci.StartAsync();
        // The official REST client accepts an explicit HTTP emulator BaseUri. The GAPIC REST
        // adapter used by Google.Cloud.Billing currently selects HTTPS even with insecure credentials.
        using var client = new CloudbillingService(new BaseClientService.Initializer
        {
            BaseUri = floci.GetEndpoint() + "/", ApplicationName = "Testcontainers-service-parity",
        });
        const string account = "billingAccounts/000000-AAAAAA-BBBBBB";
        await client.Projects.UpdateBillingInfo(new ProjectBillingInfo { BillingAccountName = account }, "projects/" + project).ExecuteAsync();
        var info = await client.Projects.GetBillingInfo("projects/" + project).ExecuteAsync();
        Assert.Equal(project, info.ProjectId);
        Assert.Equal(account, info.BillingAccountName);
        Assert.True(info.BillingEnabled);
    }
}
