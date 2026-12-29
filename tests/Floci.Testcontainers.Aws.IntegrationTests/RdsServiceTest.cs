using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ContainersListParameters = Docker.DotNet.Models.ContainersListParameters;
using DotNet.Testcontainers.Configurations;
using System.Threading.Tasks;
using Amazon.RDS;
using Amazon.RDS.Model;
using Npgsql;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class RdsServiceTest : IAsyncLifetime
{
    private bool _disposed;

    private const string MasterUsername = "testuser";
    private const string MasterUserPassword = "testpassword123";
    private const string InstanceId = "test-instance";

    // Base port 7010 avoids the default 7000, which collides with macOS Control Center
    // (AirPlay Receiver) — that listens on *:7000 and would intercept host connections.
    private readonly FlociContainer _floci = new FlociBuilder(TestImages.Floci)
        .WithRds(new RdsConfig { ProxyBasePort = 7010, ProxyMaxConnections = 17, ProxyBackendConnectTimeoutMillis = 5000 })
        .WithEnvironment("FLOCI_SERVICES_RDS_PROXY_BASE_PORT", "17110")
        .WithEnvironment("FLOCI_SERVICES_RDS_PROXY_MAX_PORT", "17111")
        .Build();

    public Task InitializeAsync() => _floci.StartAsync();

    public async Task DisposeAsync()
    {
        if (_disposed) { return; }
        // Delete the instance so Floci tears down the sibling database container it spawned.
        // Those siblings are Floci-managed (not Testcontainers/Ryuk-tracked), so without this
        // they leak — and since they're named after the instance id, a leak would collide on
        // the next run. Best-effort: the container is torn down regardless immediately after.
        try
        {
            using var rds = CreateClient();
            await rds.DeleteDBInstanceAsync(new DeleteDBInstanceRequest
            {
                DBInstanceIdentifier = InstanceId,
                SkipFinalSnapshot = true,
            });
        }
        catch (AmazonRDSException)
        {
            // The container is being disposed anyway; nothing actionable here.
        }

        await _floci.DisposeAsync();
    }

    private AmazonRDSClient CreateClient()
    {
        return new AmazonRDSClient(
            _floci.AccessKey,
            _floci.SecretKey,
            new AmazonRDSConfig
            {
                ServiceURL = _floci.GetEndpoint(),
                AuthenticationRegion = _floci.Region,
            });
    }

    [Fact]
    public async Task CreatesPostgresInstanceAndConnects()
    {
        using var rds = CreateClient();

        var creation = await rds.CreateDBInstanceAsync(new CreateDBInstanceRequest
        {
            DBInstanceIdentifier = InstanceId,
            Engine = "postgres",
            DBInstanceClass = "db.t3.micro",
            MasterUsername = MasterUsername,
            MasterUserPassword = MasterUserPassword,
            AllocatedStorage = 20,
        });

        var endpoint = await WaitForEndpointAsync(rds, InstanceId);
        Assert.NotNull(endpoint.Port);
        Assert.InRange(endpoint.Port.Value, 17110, 17111);

        // Floci returns the proxy as "localhost"; the proxy port is published on the host
        // loopback. Use 127.0.0.1 explicitly to avoid Npgsql resolving localhost to IPv6 (::1),
        // which Testcontainers does not publish to.
        var host = endpoint.Address is "localhost" or "127.0.0.1" ? "127.0.0.1" : endpoint.Address;
        var connectionString =
            $"Host={host};Port={endpoint.Port};Username={MasterUsername};" +
            $"Password={MasterUserPassword};Database=postgres;Timeout=3;SSL Mode=Disable";

        var result = await ConnectAndQueryWithRetryAsync(connectionString, endpoint);

        Assert.Equal("behavioral-rds", Convert.ToString(result));
        var created = creation.HttpStatusCode == System.Net.HttpStatusCode.OK && creation.DBInstance.DBInstanceIdentifier == InstanceId;
        Assert.True(created);
        var resourceNamespace = _floci.ResourceNamespace;
        Assert.False(string.IsNullOrEmpty(resourceNamespace));
        using var docker = TestcontainersSettings.OS.DockerEndpointAuthConfig.GetDockerClientBuilder(Guid.NewGuid()).Build();
        var inspected = await docker.Containers.InspectContainerAsync(_floci.Id);
        var inspectedImage = inspected.Config?.Image ?? throw new InvalidOperationException("Inspected emulator has no image reference.");
        var siblingsBeforeDelete = await docker.Containers.ListContainersAsync(SiblingFilter(resourceNamespace!));
        Assert.NotEmpty(siblingsBeforeDelete);
        var deletion = await rds.DeleteDBInstanceAsync(new DeleteDBInstanceRequest { DBInstanceIdentifier = InstanceId, SkipFinalSnapshot = true });
        var deleted = false;
        for (var attempt = 0; attempt < 30; attempt++)
        {
            try { await rds.DescribeDBInstancesAsync(new DescribeDBInstancesRequest { DBInstanceIdentifier = InstanceId }); }
            catch (DBInstanceNotFoundException) { deleted = deletion.HttpStatusCode == System.Net.HttpStatusCode.OK; break; }
            await Task.Delay(200);
        }
        Assert.True(deleted);
        var hostMatches = CanonicalHost(endpoint.Address) == CanonicalHost(_floci.Hostname);
        Assert.True(hostMatches);
        await _floci.DisposeAsync();
        _disposed = true;
        var siblings = await docker.Containers.ListContainersAsync(SiblingFilter(resourceNamespace!));
        Assert.Empty(siblings);
        var output = Environment.GetEnvironmentVariable("BEHAVIOR_RESULTS");
        if (!string.IsNullOrEmpty(output))
        {
            File.WriteAllText(output, JsonSerializer.Serialize(new
            {
                schema = 1, language = "dotnet", input_sha256 = Environment.GetEnvironmentVariable("BEHAVIOR_INPUT_SHA256"),
                contract_sha256 = Environment.GetEnvironmentVariable("BEHAVIOR_CONTRACT_SHA256"),
                results = new[] { new
                {
                    case_id = "aws.rds.sql-lifecycle", tier = "sdk", status = "pass", test_id = typeof(RdsServiceTest).FullName + "." + nameof(CreatesPostgresInstanceAndConnects),
                    observed = new { query_value = Convert.ToString(result), created, deleted, siblings_after_stop = siblings.Count, advertised_endpoint_host_matches = hostMatches },
                    runtime = new { image = inspectedImage, image_id = inspected.Image, container_id = inspected.ID, resource_namespace = resourceNamespace, siblings_before_delete = siblingsBeforeDelete.Count },
                } },
            }));
        }
    }

    private static string CanonicalHost(string host) => host is "localhost" or "127.0.0.1" or "::1" ? "loopback" : host;

    private static ContainersListParameters SiblingFilter(string resourceNamespace) => new()
    {
        All = true,
        Filters = new Dictionary<string, IDictionary<string, bool>>
        {
            ["label"] = new Dictionary<string, bool> { [FlociHost.NamespaceLabel + "=" + resourceNamespace] = true },
        },
    };

    // The backing Postgres container needs a few seconds to start accepting connections.
    private static async Task<object?> ConnectAndQueryWithRetryAsync(string connectionString, Endpoint endpoint)
    {
        NpgsqlException? lastError = null;
        for (var attempt = 0; attempt < 20; attempt++)
        {
            try
            {
                await using var connection = new NpgsqlConnection(connectionString);
                await connection.OpenAsync();
                await using (var write = new NpgsqlCommand("CREATE TABLE IF NOT EXISTS behavior_probe (id integer PRIMARY KEY, value text NOT NULL); INSERT INTO behavior_probe VALUES (1, 'behavioral-rds') ON CONFLICT (id) DO UPDATE SET value = EXCLUDED.value", connection))
                {
                    await write.ExecuteNonQueryAsync();
                }
                await using var command = new NpgsqlCommand("SELECT value FROM behavior_probe WHERE id = 1", connection);
                return await command.ExecuteScalarAsync();
            }
            catch (NpgsqlException ex)
            {
                lastError = ex;
                await Task.Delay(1000);
            }
        }

        throw new Xunit.Sdk.XunitException(
            $"Could not connect to RDS endpoint {endpoint.Address}:{endpoint.Port} after retries. " +
            $"Last error: {lastError?.Message}");
    }

    // Floci returns the proxy endpoint (e.g. localhost:7001) once the instance is provisioned.
    private static async Task<Endpoint> WaitForEndpointAsync(AmazonRDSClient rds, string instanceId)
    {
        for (var attempt = 0; attempt < 30; attempt++)
        {
            var response = await rds.DescribeDBInstancesAsync(
                new DescribeDBInstancesRequest { DBInstanceIdentifier = instanceId });

            var endpoint = response.DBInstances[0].Endpoint;
            if (endpoint != null && !string.IsNullOrEmpty(endpoint.Address))
            {
                return endpoint;
            }

            await Task.Delay(1000);
        }

        throw new Xunit.Sdk.XunitException("RDS instance did not expose an endpoint within the timeout.");
    }
}
