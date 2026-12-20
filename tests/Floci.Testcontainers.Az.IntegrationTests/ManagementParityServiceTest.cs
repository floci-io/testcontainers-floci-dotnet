using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Floci.Testcontainers.Az;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class ManagementParityServiceTest : IAsyncLifetime
{
    private readonly FlociAzContainer _floci = new FlociAzBuilder(TestImages.FlociAz)
        .WithAuthorization(new AuthorizationConfig()).WithDeployments(new DeploymentsConfig())
        .WithManagementGroups(new ManagementGroupsConfig()).WithResourceGraph(new ResourceGraphConfig()).Build();
    private readonly HttpClient _http = new();
    private const string Subscription = "00000000-0000-0000-0000-000000000001";

    public async Task InitializeAsync() { await _floci.StartAsync(); _http.BaseAddress = new Uri(_floci.GetEndpoint()); }
    public async Task DisposeAsync() { _http.Dispose(); await _floci.DisposeAsync(); }

    private async Task<JsonElement> Request(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null) { request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"); }
        using var response = await _http.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{method} {path}: {(int)response.StatusCode} {text}");
        if (String.IsNullOrEmpty(text)) { return default; }
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    [Fact]
    public async Task AuthorizationListsTheBuiltInReaderRole()
    {
        var response = await Request(HttpMethod.Get, $"/subscriptions/{Subscription}/providers/Microsoft.Authorization/roleDefinitions?api-version=2022-04-01&$filter=roleName%20eq%20'Reader'");
        Assert.Contains(response.GetProperty("value").EnumerateArray(), role => role.GetProperty("name").GetString() == "acdd72a7-3385-48ef-bd42-f606fba81ae7");
    }

    [Fact]
    public async Task ManagementGroupCreationCanBeReadBack()
    {
        var group = "tc-" + Guid.NewGuid().ToString("N");
        var path = $"/providers/Microsoft.Management/managementGroups/{group}?api-version=2023-04-01";
        await Request(HttpMethod.Put, path, new { properties = new { displayName = "Testcontainers group" } });
        try
        {
            var response = await Request(HttpMethod.Get, path);
            Assert.Equal("Testcontainers group", response.GetProperty("properties").GetProperty("displayName").GetString());
        }
        finally { await Request(HttpMethod.Delete, path); }
    }

    [Fact]
    public async Task ResourceGraphFindsTheCreatedResourceGroup()
    {
        var name = "tc-" + Guid.NewGuid().ToString("N");
        var path = $"/subscriptions/{Subscription}/resourcegroups/{name}?api-version=2022-09-01";
        await Request(HttpMethod.Put, path, new { location = "eastus" });
        try
        {
            var response = await Request(HttpMethod.Post, "/providers/Microsoft.ResourceGraph/resources?api-version=2024-04-01", new
            {
                query = $"resourcecontainers | where type =~ 'microsoft.resources/subscriptions/resourcegroups' | where name == '{name}' | project name, location",
                subscriptions = new[] { Subscription },
            });
            Assert.Equal(1, response.GetProperty("totalRecords").GetInt32());
            Assert.Equal(name, response.GetProperty("data")[0].GetProperty("name").GetString());
        }
        finally { await Request(HttpMethod.Delete, path); }
    }

    [Fact]
    public async Task DeploymentCreatesAStorageAccount()
    {
        var group = "tc-" + Guid.NewGuid().ToString("N");
        var scope = $"/subscriptions/{Subscription}/resourcegroups/{group}";
        await Request(HttpMethod.Put, scope + "?api-version=2022-09-01", new { location = "eastus" });
        try
        {
            var account = "tc" + Guid.NewGuid().ToString("N").Substring(0, 12);
            var deployment = scope + "/providers/Microsoft.Resources/deployments/storage?api-version=2025-04-01";
            await Request(HttpMethod.Put, deployment, new
            {
                properties = new
                {
                    mode = "Incremental", template = new
                    {
                        contentVersion = "1.0.0.0", resources = new[] { new
                        {
                            type = "Microsoft.Storage/storageAccounts", apiVersion = "2023-05-01", name = account,
                            location = "eastus", sku = new { name = "Standard_LRS" }, kind = "StorageV2",
                        } },
                    },
                },
            });
            var deadline = DateTime.UtcNow.AddSeconds(30);
            while (true)
            {
                var result = await Request(HttpMethod.Get, deployment);
                if (result.GetProperty("properties").GetProperty("provisioningState").GetString() == "Succeeded") { break; }
                Assert.True(DateTime.UtcNow < deadline, "Deployment did not succeed within 30 seconds.");
                await Task.Delay(250);
            }
            var created = await Request(HttpMethod.Get, scope + $"/providers/Microsoft.Storage/storageAccounts/{account}?api-version=2023-05-01");
            Assert.Equal(account, created.GetProperty("name").GetString());
        }
        finally { await Request(HttpMethod.Delete, scope + "?api-version=2022-09-01"); }
    }
}
