using System.Text.Json;
using Floci.Testcontainers.Core;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class EnvironmentAliasesTest
{
    [Fact]
    public void GeneratedMapsMatchThePinnedCoreAliasContractAndPreserveExplicitSettings()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "contract/configuration-aliases.json")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(root.FullName, "contract/configuration-aliases.json")));
        foreach (var pair in fixture.RootElement.GetProperty("aliases").EnumerateObject())
        {
            var canonical = pair.Name;
            var legacy = pair.Value.GetString()!;
            var generated = FlociServiceConfigs.Empty.With(new Setting(canonical, "generated"));
            var env = generated.Environment(new Dictionary<string, string>());
            Assert.Equal("generated", env[canonical]);
            Assert.Equal("generated", env[legacy]);
            foreach (var explicitKey in new[] { canonical, legacy })
            {
                env = generated.Environment(new Dictionary<string, string> { [explicitKey] = "caller" });
                Assert.Equal("caller", env[canonical]);
                Assert.Equal("caller", env[legacy]);
            }

            env = generated.With(new Setting(canonical, null)).Environment(new Dictionary<string, string>());
            Assert.False(env.ContainsKey(canonical));
            Assert.False(env.ContainsKey(legacy));
            env = generated.Environment(new Dictionary<string, string> { [canonical] = "canonical", [legacy] = "legacy" });
            Assert.Equal("canonical", env[canonical]);
            Assert.Equal("canonical", env[legacy]);
        }
    }

    [Fact]
    public void BuilderEmitsCanonicalAndLegacyExplicitNetworkSettings()
    {
        Assert.Equal("FLOCI_DOCKER_NETWORK", AwsCloud.Descriptor.NetworkEnv);
        var builder = new FlociBuilder("floci/floci:latest").WithEnvironment("FLOCI_SERVICES_DOCKER_NETWORK", "caller");
        Assert.Equal("caller", builder.Environments["FLOCI_DOCKER_NETWORK"]);
        Assert.Equal("caller", builder.Environments["FLOCI_SERVICES_DOCKER_NETWORK"]);
        var unrelated = new Dictionary<string, string> { ["FLOCI_GCP_SERVICES_GKE_DOCKER_NETWORK"] = "gke", ["FLOCI_WRONG_DOCKER_NETWORK"] = "other" };
        Assert.Equal(unrelated.Count, EnvironmentAliases.Expand(unrelated).Count);
    }

    private sealed record Setting(string Key, string? Value) : FlociServiceConfig
    {
        protected override string ServiceKey => "TEST";

        protected override void AddSettings(IDictionary<string, string> env, string prefix)
        {
            if (Value != null)
            {
                env[Key] = Value;
            }
        }
    }
}
