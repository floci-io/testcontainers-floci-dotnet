using System;
using System.IO;
using System.Threading.Tasks;
using Floci.Testcontainers.Oci;
using Npgsql;
using Oci.Common.Auth;
using Oci.Common.Model;
using Oci.CoreService;
using Oci.CoreService.Models;
using Oci.CoreService.Requests;
using Oci.PsqlService;
using Oci.PsqlService.Models;
using Oci.PsqlService.Requests;
using Xunit;

namespace Floci.Testcontainers.Oci.Tests;

public sealed class PsqlServiceTest
{
    [Fact]
    public async Task CreatesARealDatabaseAndConnectsUsingItsOwnCertificate()
    {
        await using var floci = new FlociOciBuilder(TestImages.FlociOci)
            .WithEnvironment("FLOCI_OCI_DOCKER_ENDPOINT_MODE", "published")
            .WithPsql(new PsqlConfig { Mock = false, BasePort = 25432, PortsCount = 2 }).Build();
        await floci.StartAsync();
        var directory = Directory.CreateTempSubdirectory("floci-psql-sdk-").FullName;
        try
        {
            var key = Path.Combine(directory, "key.pem");
            var config = Path.Combine(directory, "config");
            await File.WriteAllTextAsync(key, floci.GetPrivateKeyPem());
            await File.WriteAllTextAsync(config, floci.GetConfigFileContents(key));
            var provider = new ConfigFileAuthenticationDetailsProvider(config, "DEFAULT");
            using var network = new VirtualNetworkClient(provider);
            network.SetEndpoint(floci.GetEndpoint()); network.SetRealmSpecificEndpointTemplate(null);
            var vcn = await network.CreateVcn(new CreateVcnRequest { CreateVcnDetails = new CreateVcnDetails
            {
                CompartmentId = floci.TenancyId, CidrBlock = "10.71.0.0/16", DisplayName = "psql-test",
            } });
            var subnet = await network.CreateSubnet(new CreateSubnetRequest { CreateSubnetDetails = new CreateSubnetDetails
            {
                CompartmentId = floci.TenancyId, VcnId = vcn.Vcn.Id, CidrBlock = "10.71.1.0/24", DisplayName = "psql-subnet",
            } });
            using var client = new PostgresqlClient(provider);
            client.SetEndpoint(floci.GetEndpoint()); client.SetRealmSpecificEndpointTemplate(null);
            var created = await client.CreateDbSystem(new CreateDbSystemRequest { CreateDbSystemDetails = new CreateDbSystemDetails
            {
                CompartmentId = floci.TenancyId, DisplayName = "psql-" + Guid.NewGuid().ToString("N"), DbVersion = "16",
                Shape = "PostgreSQL.VM.Standard.E4.Flex.2.32GB",
                StorageDetails = new OciOptimizedStorageDetails { IsRegionallyDurable = true },
                NetworkDetails = new NetworkDetails { SubnetId = subnet.Subnet.Id },
                Credentials = new Credentials { Username = "fixture_admin", PasswordDetails = new PlainTextPasswordDetails { Password = "Synthetic_Psql_42!" } },
            } });
            var id = created.DbSystem.Id;
            try
            {
                var deadline = DateTime.UtcNow.AddMinutes(3);
                while (true)
                {
                    var state = (await client.GetDbSystem(new GetDbSystemRequest { DbSystemId = id })).DbSystem.LifecycleState.ToString();
                    if (String.Equals(state, "Active", StringComparison.OrdinalIgnoreCase)) { break; }
                    Assert.NotEqual("Failed", state);
                    Assert.True(DateTime.UtcNow < deadline, "Database never became ACTIVE.");
                    await Task.Delay(500);
                }
                var details = (await client.GetConnectionDetails(new GetConnectionDetailsRequest { DbSystemId = id })).ConnectionDetails;
                var certificate = Path.Combine(directory, "postgres-ca.pem");
                await File.WriteAllTextAsync(certificate, details.CaCertificate);
                var connectionString = new NpgsqlConnectionStringBuilder
                {
                    Host = details.PrimaryDbEndpoint.Fqdn, Port = Convert.ToInt32(details.PrimaryDbEndpoint.Port),
                    Username = "fixture_admin", Password = "Synthetic_Psql_42!", Database = "postgres",
                    SslMode = SslMode.VerifyFull, RootCertificate = certificate, Timeout = 15,
                }.ConnectionString;
                await using var connection = new NpgsqlConnection(connectionString);
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand("SELECT 40 + 2", connection);
                Assert.Equal(42, await command.ExecuteScalarAsync());
            }
            finally
            {
                await client.DeleteDbSystem(new DeleteDbSystemRequest { DbSystemId = id });
                var deadline = DateTime.UtcNow.AddMinutes(2);
                while (true)
                {
                    try
                    {
                        var state = (await client.GetDbSystem(new GetDbSystemRequest { DbSystemId = id })).DbSystem.LifecycleState.ToString();
                        if (String.Equals(state, "Deleted", StringComparison.OrdinalIgnoreCase)) { break; }
                    }
                    catch (OciException exception) when (Convert.ToInt32(exception.StatusCode) == 404) { break; }
                    Assert.True(DateTime.UtcNow < deadline, "Database deletion did not complete.");
                    await Task.Delay(500);
                }
            }
        }
        finally { Directory.Delete(directory, true); }
    }
}
