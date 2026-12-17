using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using Floci.Testcontainers.Az;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class SidecarImageServiceTest
{
    // Synthetic fixture credentials only. The bcrypt hash is for synthetic-password.
    private const string Htpasswd = "synthetic-user:$2y$05$KhLJASFGwyQWJCDRlPaBgeksxwAe0Up.f6m9aL6gjIja6cpMnytn2\n";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ServiceBusAndPostgresPullThroughAuthenticatedSubstitution(bool preContract)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(8));
        await using var registry = new ContainerBuilder("registry:2")
            .WithPortBinding(5000, true)
            .WithEnvironment("REGISTRY_AUTH", "htpasswd")
            .WithEnvironment("REGISTRY_AUTH_HTPASSWD_REALM", "synthetic-test-registry")
            .WithEnvironment("REGISTRY_AUTH_HTPASSWD_PATH", "/auth/htpasswd")
            .WithResourceMapping(Encoding.UTF8.GetBytes(Htpasswd), FilePath.Of("/auth/htpasswd"))
            .WithWaitStrategy(Wait.ForUnixContainer().UntilMessageIsLogged("listening on"))
            .Build();
        await registry.StartAsync(cts.Token);
        var registryHost = "localhost:" + registry.GetMappedPublicPort(5000);
        using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
        using (var unauthenticated = await http.GetAsync("http://" + registry.Hostname + ":" + registry.GetMappedPublicPort(5000) + "/v2/", cts.Token))
        {
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        }

        var artemis = preContract ? "apache/activemq-artemis:2.44.0" : "apache/artemis:2.57.0";
        var images = new Dictionary<string, string>
        {
            [artemis] = registryHost + "/fixture/artemis:fixture",
            ["postgres:17-alpine"] = registryHost + "/fixture/postgres:17-alpine",
        };
        using var docker = TestcontainersSettings.OS.DockerEndpointAuthConfig.GetDockerClientBuilder(Guid.NewGuid()).Build();
        var auth = new AuthConfig { ServerAddress = registryHost, Username = "synthetic-user", Password = "synthetic-password" };

        var previousSubstitution = TestcontainersSettings.ImageNameSubstitution;
        var previousDirectory = Environment.GetEnvironmentVariable("DOCKER_CONFIG");
        var previousAuth = Environment.GetEnvironmentVariable("DOCKER_AUTH_CONFIG");
        var directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "floci-registry-" + Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(directory);
        try
        {
            foreach (var image in images)
            {
                var original = new DockerImage(image.Key);
                try
                {
                    _ = await docker.Images.InspectImageAsync(image.Key, cts.Token);
                }
                catch (DockerImageNotFoundException)
                {
                    await docker.Images.CreateImageAsync(new ImagesCreateParameters { FromImage = original.Repository, Tag = original.Tag },
                        new AuthConfig(), new FailOnImageError(), cts.Token);
                }
                var target = new DockerImage(image.Value);
                await docker.Images.TagImageAsync(image.Key, new ImageTagParameters { RepositoryName = registryHost + "/" + target.Repository, Tag = target.Tag }, cts.Token);
                await docker.Images.PushImageAsync(registryHost + "/" + target.Repository, new ImagePushParameters { Tag = target.Tag }, auth,
                    new FailOnImageError(), cts.Token);
                // Force Floci to authenticate to the registry rather than finding the mirrored tag in cache.
                await docker.Images.DeleteImageAsync(image.Value, new ImageDeleteParameters { Force = true }, cts.Token);
            }
            Environment.SetEnvironmentVariable("DOCKER_CONFIG", directory);
            Environment.SetEnvironmentVariable("DOCKER_AUTH_CONFIG", JsonSerializer.Serialize(new
            {
                auths = new Dictionary<string, object>
                {
                    [registryHost] = new { auth = Convert.ToBase64String(Encoding.UTF8.GetBytes("synthetic-user:synthetic-password")) },
                },
            }));
            TestcontainersSettings.ImageNameSubstitution = image => images.TryGetValue(image.FullName, out var target) ? new DockerImage(target) : image;
            await using var floci = new FlociAzBuilder(preContract ? TestImages.FlociAzPreContract : TestImages.FlociAz)
                .WithEventHub(new EventHubConfig { Enabled = false })
                .WithServiceBus(new ServiceBusConfig { Mocked = false })
                // The older emulator has the documented published-endpoint limitation (#151).
                .WithEnvironment("FLOCI_AZ_DOCKER_ENDPOINT_MODE", preContract ? "auto" : "published")
                .WithEnvironment("FLOCI_AZ_SERVICES_SERVICE_BUS_AMQP_PORT", "0")
                .WithEnvironment("FLOCI_AZ_SERVICES_SERVICE_BUS_AMQP_TLS_PORT", "0")
                .WithSidecarImageSubstitution()
                .Build();
            await floci.StartAsync(cts.Token);
            var busPath = floci.GetEndpoint() + "/" + floci.AccountName + "-servicebus/namespaces/registry-proof";
            var postgresPath = floci.GetEndpoint() + "/" + floci.AccountName + "-postgres/flexibleServers/registry-proof";
            try
            {
                using var busBody = new StringContent("{}", Encoding.UTF8, "application/json");
                using var busResponse = await http.PutAsync(busPath, busBody, cts.Token);
                busResponse.EnsureSuccessStatusCode();
                using var postgresBody = new StringContent("{\"properties\":{\"administratorLogin\":\"fixture\",\"administratorLoginPassword\":\"synthetic-database-password\",\"version\":\"17\"}}", Encoding.UTF8, "application/json");
                using var postgresResponse = await http.PutAsync(postgresPath, postgresBody, cts.Token);
                postgresResponse.EnsureSuccessStatusCode();
                var siblings = await docker.Containers.ListContainersAsync(new ContainersListParameters
                {
                    Filters = new Dictionary<string, IDictionary<string, bool>>
                    {
                        ["label"] = new Dictionary<string, bool> { [FlociHost.NamespaceLabel + "=" + floci.ResourceNamespace] = true },
                    },
                }, cts.Token);
                Assert.Contains(siblings, container => container.Image == images[artemis]);
                Assert.Contains(siblings, container => container.Image == images["postgres:17-alpine"]);
            }
            catch
            {
                var logs = await floci.GetLogsAsync();
                var diagnostic = (logs.Stdout + logs.Stderr).Replace("synthetic-password", "[redacted]")
                    .Replace("synthetic-database-password", "[redacted]")
                    .Replace(Convert.ToBase64String(Encoding.UTF8.GetBytes("synthetic-user:synthetic-password")), "[redacted]");
                System.IO.Directory.CreateDirectory("TestResults");
                await System.IO.File.WriteAllTextAsync("TestResults/sidecar-" + preContract + ".log", diagnostic);
                throw;
            }
            finally
            {
                using var busDeleted = await http.DeleteAsync(busPath);
                using var postgresDeleted = await http.DeleteAsync(postgresPath);
                if (busDeleted.StatusCode != HttpStatusCode.NotFound) busDeleted.EnsureSuccessStatusCode();
                if (postgresDeleted.StatusCode != HttpStatusCode.NotFound) postgresDeleted.EnsureSuccessStatusCode();
            }
        }
        finally
        {
            TestcontainersSettings.ImageNameSubstitution = previousSubstitution;
            Environment.SetEnvironmentVariable("DOCKER_CONFIG", previousDirectory);
            Environment.SetEnvironmentVariable("DOCKER_AUTH_CONFIG", previousAuth);
            System.IO.Directory.Delete(directory, true);
            foreach (var image in images.Values)
            {
                try
                {
                    await docker.Images.DeleteImageAsync(image, new ImageDeleteParameters { Force = true }, CancellationToken.None);
                }
                catch (DockerImageNotFoundException)
                {
                    // A setup failure may occur before this fixture tag is created or pulled.
                }
            }
        }
    }

    private sealed class FailOnImageError : IProgress<JSONMessage>
    {
        public void Report(JSONMessage message)
        {
            if (message.Error is not null)
            {
                throw new InvalidOperationException("A synthetic-registry fixture image operation failed.");
            }
        }
    }
}
