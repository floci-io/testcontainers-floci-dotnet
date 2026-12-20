using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Floci.Testcontainers.Oci;
using Oci.Common.Auth;
using Oci.TenantmanagercontrolplaneService;
using Oci.TenantmanagercontrolplaneService.Requests;
using Oci.TenantmanagercontrolplaneService.Models;
using Oci.GovernancerulescontrolplaneService;
using Oci.GovernancerulescontrolplaneService.Models;
using Oci.GovernancerulescontrolplaneService.Requests;
using Oci.PsqlService;
using Oci.PsqlService.Requests;
using Xunit;

namespace Floci.Testcontainers.Oci.Tests;

public sealed class ServiceParitySdkTest : IAsyncLifetime
{
    private readonly FlociOciContainer _floci = new FlociOciBuilder(TestImages.FlociOci)
        .WithOrganizations(new OciOrganizationsConfig()).WithGovernanceRules(new GovernanceRulesConfig())
        .WithPsql(new PsqlConfig { Mock = true }).Build();
    private string? _directory;
    private ConfigFileAuthenticationDetailsProvider _provider = null!;

    public async Task InitializeAsync()
    {
        await _floci.StartAsync();
        _directory = Directory.CreateTempSubdirectory("floci-service-sdk-").FullName;
        var key = Path.Combine(_directory, "key.pem");
        var config = Path.Combine(_directory, "config");
        await File.WriteAllTextAsync(key, _floci.GetPrivateKeyPem());
        await File.WriteAllTextAsync(config, _floci.GetConfigFileContents(key));
        _provider = new ConfigFileAuthenticationDetailsProvider(config, "DEFAULT");
    }

    public async Task DisposeAsync()
    {
        await _floci.DisposeAsync();
        if (_directory is not null) { Directory.Delete(_directory, true); }
    }

    [Fact]
    public async Task OrganizationsCreatesAChildTenancyAndListsItThroughTheSdk()
    {
        using var client = new OrganizationClient(_provider);
        client.SetEndpoint(_floci.GetEndpoint()); client.SetRealmSpecificEndpointTemplate(null);
        await client.CreateChildTenancy(new CreateChildTenancyRequest
        {
            CreateChildTenancyDetails = new CreateChildTenancyDetails
            {
                CompartmentId = _floci.TenancyId, TenancyName = "child-" + Guid.NewGuid().ToString("N"),
                HomeRegion = _floci.Region, AdminEmail = "admin@example.test",
            },
        });
        var response = await client.ListOrganizations(new ListOrganizationsRequest { CompartmentId = _floci.TenancyId });
        var organization = Assert.Single(response.OrganizationCollection.Items);
        var members = await client.ListOrganizationTenancies(new ListOrganizationTenanciesRequest { OrganizationId = organization.Id });
        Assert.Contains(members.OrganizationTenancyCollection.Items, member => member.TenancyId == _floci.TenancyId);
        Assert.Contains(members.OrganizationTenancyCollection.Items, member => member.TenancyId != _floci.TenancyId);
    }

    [Fact]
    public async Task GovernanceRulesCreatesAndReadsAllowedRegionsThroughTheSdk()
    {
        using var client = new GovernanceRuleClient(_provider);
        client.SetEndpoint(_floci.GetEndpoint()); client.SetRealmSpecificEndpointTemplate(null);
        var created = await client.CreateGovernanceRule(new CreateGovernanceRuleRequest
        {
            CreateGovernanceRuleDetails = new CreateGovernanceRuleDetails
            {
                CompartmentId = _floci.TenancyId, DisplayName = "regions-" + Guid.NewGuid().ToString("N"),
                Type = GovernanceRuleType.AllowedRegions, CreationOption = CreationOption.Template,
                Template = new AllowedRegionsTemplate { DisplayName = "default region", Regions = new[] { _floci.Region }.ToList() },
            },
        });
        var id = created.GovernanceRule.Id;
        try
        {
            var fetched = await client.GetGovernanceRule(new GetGovernanceRuleRequest { GovernanceRuleId = id });
            var template = Assert.IsType<AllowedRegionsTemplate>(fetched.GovernanceRule.Template);
            Assert.Contains(_floci.Region, template.Regions);
        }
        finally { await client.DeleteGovernanceRule(new DeleteGovernanceRuleRequest { GovernanceRuleId = id }); }
    }

    [Fact]
    public async Task PsqlSdkListsTheSupportedShape()
    {
        using var client = new PostgresqlClient(_provider);
        client.SetEndpoint(_floci.GetEndpoint()); client.SetRealmSpecificEndpointTemplate(null);
        var response = await client.ListShapes(new ListShapesRequest { CompartmentId = _floci.TenancyId });
        Assert.Contains(response.ShapeCollection.Items, shape => shape.Shape == "VM.Standard.E4.Flex");
    }
}
