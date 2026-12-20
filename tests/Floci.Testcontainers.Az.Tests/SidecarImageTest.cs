using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Images;
using Floci.Testcontainers.Az;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class SidecarImageTest
{
    public static IEnumerable<object[]> TypedImages() => new object[][]
    {
        new object[] { new AcrConfig(), "DefaultImage", "ACR_DEFAULT_IMAGE" },
        new object[] { new AksConfig(), "DefaultImage", "AKS_DEFAULT_IMAGE" },
        new object[] { new EventHubConfig(), "ArtemisImage", "EVENT_HUB_ARTEMIS_IMAGE" },
        new object[] { new EventHubConfig { KafkaEnabled = true }, "RedpandaImage", "EVENT_HUB_REDPANDA_IMAGE" },
        new object[] { new MariaDbConfig(), "Image", "MARIA_DB_IMAGE" },
        new object[] { new MySqlConfig(), "Image", "MYSQL_IMAGE" },
        new object[] { new PostgresConfig(), "Image", "POSTGRES_IMAGE" },
        new object[] { new RedisConfig(), "DefaultImage", "REDIS_DEFAULT_IMAGE" },
        new object[] { new ServiceBusConfig { Mocked = false }, "ArtemisImage", "SERVICE_BUS_ARTEMIS_IMAGE" },
        new object[] { new SqlConfig { DataPlaneProvider = SqlDataPlaneProvider.Managed }, "Image", "SQL_IMAGE" },
        new object[] { new VmConfig { Mocked = false }, "DefaultImage", "VM_DEFAULT_IMAGE" },
    };

    [Theory]
    [MemberData(nameof(TypedImages))]
    public void ExplicitTypedDefaultPinsSurviveSubstitutionAndRecordCopies(FlociServiceConfig config, string property, string suffix)
    {
        var key = "FLOCI_AZ_SERVICES_" + suffix;
        var option = new SidecarImageSubstitution(new Dictionary<string, string> { [key] = "catalog.test/replacement:tag" }, _ => null);
        var method = typeof(FlociAzBuilder).GetMethod("With" + config.GetType().Name.Replace("Config", ""), new[] { config.GetType() })!;
        var generated = (FlociAzBuilder)method.Invoke(new FlociAzBuilder("floci/floci-az:0.15.0"), new object[] { config })!;
        Assert.Equal("catalog.test/replacement:tag", option.Environment(new DockerImage("floci/floci-az:0.15.0"), generated.Environments, generated.ExplicitSidecarEnvironment)[key]);
        config.GetType().GetProperty(property)!.SetValue(config, config.GetType().GetProperty(property)!.GetValue(config));
        var cloned = config with { Enabled = true };
        var pinned = (FlociAzBuilder)method.Invoke(new FlociAzBuilder("floci/floci-az:0.15.0"), new object[] { cloned })!;
        Assert.DoesNotContain(key, option.Environment(new DockerImage("floci/floci-az:0.15.0"), pinned.Environments, pinned.ExplicitSidecarEnvironment).Keys);
    }

    [Fact]
    public void TypedDefaultsUseTheVersionCatalogButCustomTypedAndRawImagesStayAuthoritative()
    {
        const string key = "FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE";
        var option = new SidecarImageSubstitution(new Dictionary<string, string> { [key] = "apache/activemq-artemis:2.44.0" }, _ => null);
        var env = new FlociAzBuilder("floci/floci-az:0.15.0")
            .WithServiceBus(new ServiceBusConfig { Mocked = false }).Environments;
        var noRawSettings = new Dictionary<string, string>();
        Assert.Equal("apache/activemq-artemis:2.44.0", option.Environment(new DockerImage("floci/floci-az:0.15.0"), env, noRawSettings)[key]);
        var custom = new FlociAzBuilder("floci/floci-az:0.15.0")
            .WithServiceBus(new ServiceBusConfig { Mocked = false, ArtemisImage = "private.test/artemis:custom" });
        Assert.DoesNotContain(key, option.Environment(new DockerImage("floci/floci-az:0.15.0"), custom.Environments, custom.ExplicitSidecarEnvironment).Keys);
        Assert.DoesNotContain(key, option.Environment(new DockerImage("floci/floci-az:0.15.0"), env,
            new Dictionary<string, string> { [key] = new ServiceBusConfig().ArtemisImage }).Keys);
    }

    [Fact]
    public void AppliesSubstitutionBeforePrefixAndResolvesEachRegistryOnce()
    {
        var previous = TestcontainersSettings.ImageNameSubstitution;
        var prefix = TestcontainersSettings.HubImageNamePrefix;
        try
        {
            TestcontainersSettings.ImageNameSubstitution = image => new DockerImage("organization/" + image.FullName);
            TestcontainersSettings.HubImageNamePrefix = "mirror.test/cache/";
            var lookups = 0;
            var option = new SidecarImageSubstitution(new Dictionary<string, string>
            {
                ["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"] = "apache/artemis:test",
                ["FLOCI_AZ_SERVICES_EVENT_HUB_ARTEMIS_IMAGE"] = "apache/artemis:test",
            }, registry =>
            {
                Assert.Equal("mirror.test", registry);
                lookups++;
                return new SidecarRegistryCredentials("synthetic-user", "synthetic-password");
            });
            var result = option.Environment(new DockerImage("floci/floci-az:custom"), new Dictionary<string, string>
            {
                ["FLOCI_AZ_SERVICES_SERVICE_BUS_MOCKED"] = "false",
            });
            Assert.Equal("mirror.test/cache/organization/apache/artemis:test", result["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"]);
            Assert.Equal(1, lookups);
            Assert.Equal("synthetic-password", result["FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_0__PASSWORD"]);
        }
        finally
        {
            TestcontainersSettings.ImageNameSubstitution = previous;
            TestcontainersSettings.HubImageNamePrefix = prefix;
        }
    }

    [Fact]
    public void KeepsExplicitImageAndRegistrySettings()
    {
        var env = new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_MOCKED"] = "false",
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"] = "private.test/artemis:chosen",
            ["FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_3__SERVER"] = "https://private.test",
            ["FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_3__USERNAME"] = "explicit",
            ["FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_3__PASSWORD"] = "explicit-test-password",
        };
        var option = new SidecarImageSubstitution(new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"] = "apache/artemis:test",
        }, _ => throw new Exception("Explicit registry entries must win."));
        Assert.Empty(option.Environment(new DockerImage("floci/floci-az:custom"), env));
    }

    [Fact]
    public void DoesNotReadCredentialsForDisabledOrMockedServices()
    {
        var images = new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"] = "apache/artemis:test",
        };
        var option = new SidecarImageSubstitution(images, _ => throw new Exception("No selected registry."));
        Assert.Empty(option.Environment(new DockerImage("floci/floci-az:custom"), new Dictionary<string, string>()));
        Assert.Empty(option.Environment(new DockerImage("floci/floci-az:custom"), new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_ENABLED"] = "false",
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_MOCKED"] = "false",
        }));
    }

    [Fact]
    public void DoesNotOverwriteOccupiedCredentialIndexes()
    {
        var option = new SidecarImageSubstitution(new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_EVENT_HUB_ARTEMIS_IMAGE"] = "private.test/artemis:test",
        }, _ => new SidecarRegistryCredentials("user", "password"));
        var result = option.Environment(new DockerImage("floci/floci-az:custom"), new Dictionary<string, string>
        {
            ["FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_0__SERVER"] = "other.test",
        });
        Assert.Equal("private.test", result["FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_1__SERVER"]);
        Assert.DoesNotContain("FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_0__SERVER", result.Keys);
    }

    [Fact]
    public void BindsBuiltInDefaultsToTheVerifiedImageVersion()
    {
        var option = new SidecarImageSubstitution(null, _ => null);
        Assert.Throws<InvalidOperationException>(() => option.Environment(new DockerImage("floci/floci-az:latest"), new Dictionary<string, string>()));
        var result = option.Environment(new DockerImage("floci/floci-az:0.18.0"), new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_MOCKED"] = "false",
        });
        Assert.EndsWith("apache/artemis:2.57.0", result["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"]);
        var older = option.Environment(new DockerImage("floci/floci-az:0.15.0"), new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_MOCKED"] = "false",
        });
        Assert.EndsWith("apache/activemq-artemis:2.44.0", older["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"]);
        Assert.DoesNotContain("FLOCI_AZ_SERVICES_SEARCH_ENGINE_IMAGE", older.Keys);
        Assert.DoesNotContain("FLOCI_AZ_SERVICES_EVENT_HUB_REDPANDA_IMAGE", result.Keys);
        Assert.DoesNotContain("FLOCI_AZ_SERVICES_COSMOS_ENGINES_MONGODB_IMAGE", result.Keys);
    }

    [Fact]
    public void UsesReleasedDefaultsForTheCurrentAzureImage()
    {
        var option = new SidecarImageSubstitution(null, _ => null);
        var result = option.Environment(new DockerImage("floci/floci-az:0.20.0"), new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_EVENT_HUB_KAFKA_ENABLED"] = "true",
            ["FLOCI_AZ_SERVICES_SQL_MOCKED"] = "false",
            ["FLOCI_AZ_SERVICES_AKS_MOCKED"] = "false",
            ["FLOCI_AZ_SERVICES_COSMOS_ENGINES_GREMLIN_ENABLED"] = "true",
        });
        Assert.Equal("redpandadata/redpanda:v26.3.1", result["FLOCI_AZ_SERVICES_EVENT_HUB_REDPANDA_IMAGE"]);
        Assert.Equal("mcr.microsoft.com/mssql/server:2025-CU11-ubuntu-24.04", result["FLOCI_AZ_SERVICES_SQL_IMAGE"]);
        Assert.Equal("rancher/k3s:v1.37.2-k3s1", result["FLOCI_AZ_SERVICES_AKS_DEFAULT_IMAGE"]);
        Assert.Equal("tinkerpop/gremlin-server:3.7.8", result["FLOCI_AZ_SERVICES_COSMOS_ENGINES_GREMLIN_IMAGE"]);
    }

    [Fact]
    public void CredentialsUseHelperStoreThenInlinePrecedenceWithoutCrossRegistryLeaks()
    {
        using var json = JsonDocument.Parse("{\"credHelpers\":{\"private.test\":\"specific\"},\"credsStore\":\"global\",\"auths\":{\"private.test\":{\"auth\":\"dXNlcjpwYXNzOndpdGg6Y29sb25z\"}}}");
        var calls = new List<string>();
        var credential = DockerSidecarCredentials.FromConfig(json.RootElement, "private.test", (helper, _) =>
        {
            calls.Add(helper);
            return helper == "global" ? new SidecarRegistryCredentials("store-user", "store-password") : null;
        });
        Assert.Equal(new[] { "specific", "global" }, calls);
        Assert.Equal("store-user", credential!.Username);
        var inline = DockerSidecarCredentials.FromConfig(json.RootElement, "private.test", (_, _) => null);
        Assert.Equal("pass:with:colons", inline!.Password);
        Assert.Null(DockerSidecarCredentials.FromConfig(json.RootElement, "other.test", (_, _) => null));
        Assert.DoesNotContain("store-password", credential.ToString());
    }

    [Fact]
    public void IdentityTokensFailWithoutIncludingSecretValues()
    {
        using var json = JsonDocument.Parse("{\"auths\":{\"private.test\":{\"identitytoken\":\"synthetic-secret\"}}}");
        var error = Assert.Throws<InvalidOperationException>(() => DockerSidecarCredentials.FromConfig(json.RootElement, "private.test", (_, _) => null));
        Assert.Contains("identity-token", error.Message);
        Assert.DoesNotContain("synthetic-secret", error.ToString());
    }

    [Theory]
    [InlineData("https://index.docker.io/v1/", "docker.io")]
    [InlineData("registry-1.docker.io", "docker.io")]
    [InlineData("https://PRIVATE.test:5000/v1/", "private.test:5000")]
    public void NormalizesDockerRegistryAddresses(string value, string expected) =>
        Assert.Equal(expected, DockerSidecarCredentials.Normalize(value));

    [Fact]
    public void ReadsOnlySyntheticDockerConfigAndEnvironmentFallback()
    {
        var previousDirectory = Environment.GetEnvironmentVariable("DOCKER_CONFIG");
        var previousAuth = Environment.GetEnvironmentVariable("DOCKER_AUTH_CONFIG");
        var directory = Path.Combine(Path.GetTempPath(), "floci-auth-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            Environment.SetEnvironmentVariable("DOCKER_CONFIG", directory);
            var auth = "{\"auths\":{\"private.test\":{\"auth\":\"dXNlcjpwYXNz\"}}}";
            Environment.SetEnvironmentVariable("DOCKER_AUTH_CONFIG", auth);
            Assert.Equal("user", DockerSidecarCredentials.Resolve("private.test")!.Username);
            File.WriteAllText(Path.Combine(directory, "config.json"), auth.Replace("dXNlcjpwYXNz", Convert.ToBase64String(Encoding.UTF8.GetBytes("file-user:file-password"))));
            Assert.Equal("file-user", DockerSidecarCredentials.Resolve("private.test")!.Username);
        }
        finally
        {
            Environment.SetEnvironmentVariable("DOCKER_CONFIG", previousDirectory);
            Environment.SetEnvironmentVariable("DOCKER_AUTH_CONFIG", previousAuth);
            Directory.Delete(directory, true);
        }
    }

    [Theory]
    [InlineData("private.test", "private.test", false)]
    [InlineData("docker.io", "https://index.docker.io/v1/", false)]
    [InlineData("registry-1.docker.io", "https://index.docker.io/v1/", true)]
    public void InvokesSyntheticCredentialHelperUsingDockerProtocol(string registryHost, string helperKey, bool globalStore)
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var previousDirectory = Environment.GetEnvironmentVariable("DOCKER_CONFIG");
        var previousPath = Environment.GetEnvironmentVariable("PATH");
        var previousAuth = Environment.GetEnvironmentVariable("DOCKER_AUTH_CONFIG");
        var directory = Path.Combine(Path.GetTempPath(), "floci-helper-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var program = Path.Combine(directory, "docker-credential-floci-fixture");
            File.WriteAllText(program, "#!/bin/sh\n[ \"$1\" = get ] || exit 1\nIFS= read -r registry\n[ \"$registry\" = '" + helperKey + "' ] || exit 1\nprintf '%s\\n' '{\"Username\":\"helper-user\",\"Secret\":\"synthetic-helper-password\"}'\n");
            File.SetUnixFileMode(program, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            File.WriteAllText(Path.Combine(directory, "config.json"), globalStore
                ? "{\"credsStore\":\"floci-fixture\"}"
                : JsonSerializer.Serialize(new { credHelpers = new Dictionary<string, string> { [helperKey] = "floci-fixture" } }));
            Environment.SetEnvironmentVariable("DOCKER_CONFIG", directory);
            Environment.SetEnvironmentVariable("DOCKER_AUTH_CONFIG", null);
            Environment.SetEnvironmentVariable("PATH", directory + Path.PathSeparator + previousPath);
            var credentials = DockerSidecarCredentials.Resolve(registryHost);
            Assert.Equal("helper-user", credentials!.Username);
            Assert.Equal("synthetic-helper-password", credentials.Password);
        }
        finally
        {
            Environment.SetEnvironmentVariable("DOCKER_CONFIG", previousDirectory);
            Environment.SetEnvironmentVariable("DOCKER_AUTH_CONFIG", previousAuth);
            Environment.SetEnvironmentVariable("PATH", previousPath);
            Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void QualifiesGeneratedDockerHubImagesToMatchForwardedCredentials()
    {
        var option = new SidecarImageSubstitution(new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"] = "apache/artemis:test",
        }, registry => registry == "docker.io" ? new SidecarRegistryCredentials("synthetic-user", "synthetic-password") : null);
        var result = option.Environment(new DockerImage("floci/floci-az:custom"), new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_MOCKED"] = "false",
        });
        Assert.StartsWith("docker.io/", result["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"]);
        Assert.Equal("docker.io", result["FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_0__SERVER"]);
    }

    [Fact]
    public void ResolvesDockerHubAliasesOnlyOnce()
    {
        var calls = 0;
        var option = new SidecarImageSubstitution(new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"] = "apache/artemis:test",
            ["FLOCI_AZ_SERVICES_EVENT_HUB_ARTEMIS_IMAGE"] = "apache/artemis:test",
        }, _ => { calls++; return new SidecarRegistryCredentials("synthetic-user", "synthetic-password"); });
        var env = new Dictionary<string, string>
        {
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_MOCKED"] = "false",
            ["FLOCI_AZ_SERVICES_SERVICE_BUS_ARTEMIS_IMAGE"] = "apache/artemis:test",
            ["FLOCI_AZ_SERVICES_EVENT_HUB_ARTEMIS_IMAGE"] = "docker.io/apache/artemis:test",
        };
        var result = option.Environment(new DockerImage("floci/floci-az:custom"), env);
        Assert.Equal(1, calls);
        Assert.Single(result.Keys, key => key.EndsWith("__SERVER", StringComparison.Ordinal));
    }

    [Fact]
    public void PreservesEachExplicitHubAliasWhileSharingOneCredentialLookup()
    {
        var aliases = new[] { "docker.io", "index.docker.io", "registry-1.docker.io" };
        var keys = new[] { "FLOCI_AZ_SERVICES_EVENT_HUB_ARTEMIS_IMAGE", "FLOCI_AZ_SERVICES_POSTGRES_IMAGE", "FLOCI_AZ_SERVICES_MYSQL_IMAGE" };
        var images = keys.ToDictionary(key => key, _ => "unused:test");
        var env = keys.Select((key, index) => new KeyValuePair<string, string>(key, aliases[index] + "/private/image:test"))
            .ToDictionary(pair => pair.Key, pair => pair.Value);
        var calls = 0;
        var option = new SidecarImageSubstitution(images, registry =>
        {
            Assert.Equal("docker.io", registry);
            calls++;
            return new SidecarRegistryCredentials("synthetic-user", "synthetic-password");
        });
        var result = option.Environment(new DockerImage("custom/emulator:test"), env);
        Assert.Equal(1, calls);
        Assert.Equal(aliases.OrderBy(value => value), result.Where(pair => pair.Key.EndsWith("__SERVER", StringComparison.Ordinal)).Select(pair => pair.Value).OrderBy(value => value));
        Assert.All(keys, key => Assert.DoesNotContain(key, result.Keys));
    }

    [Theory]
    [InlineData("custom/emulator:0.18.0")]
    [InlineData("private.test/floci/floci-az:0.15.0")]
    public void CustomRepositoryRequiresAnExplicitCatalogDespiteAStockTag(string image)
    {
        var option = new SidecarImageSubstitution(null, _ => null);
        Assert.Throws<InvalidOperationException>(() => option.Environment(new DockerImage(image), new Dictionary<string, string>()));
    }

    [Fact]
    public void RecognizesStockCatalogAfterConfiguredImageSubstitution()
    {
        var previous = TestcontainersSettings.ImageNameSubstitution;
        var prefix = TestcontainersSettings.HubImageNamePrefix;
        try
        {
            TestcontainersSettings.ImageNameSubstitution = image => new DockerImage("mirror.test/cache/" + image.FullName);
            TestcontainersSettings.HubImageNamePrefix = null;
            var option = new SidecarImageSubstitution(null, _ => null);
            var result = option.Environment(SidecarImageSubstitution.Substitute(new DockerImage("floci/floci-az:0.18.0")), new Dictionary<string, string>());
            Assert.Equal("mirror.test/cache/apache/artemis:2.57.0", result["FLOCI_AZ_SERVICES_EVENT_HUB_ARTEMIS_IMAGE"]);
        }
        finally
        {
            TestcontainersSettings.ImageNameSubstitution = previous;
            TestcontainersSettings.HubImageNamePrefix = prefix;
        }
    }

}
