using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class BehaviorLifecycleTest
{
    private const string Image = "floci/floci:latest";
    private static readonly object ObservationLock = new();
    private static readonly List<object> Observations = new();
    private static int[] Ports(FlociBuilder builder) => builder.WithServiceSettings().ServicePortBindings.Keys
        .Select(key => int.Parse(key.Split('/')[0])).Where(port => port != 4566).OrderBy(port => port).ToArray();

    [Fact]
    public void RdsRangeLifecycle()
    {
        var configured = AwsTestBuilders.DisableAll(new FlociBuilder(Image)).WithRds(new RdsConfig { ProxyBasePort = 17000, ProxyPortsCount = 3 });
        var repeated = configured.WithRds(new RdsConfig { ProxyBasePort = 17000, ProxyPortsCount = 3 });
        Assert.Equal(new[] { 17000, 17001, 17002 }, Ports(configured));
        Assert.Equal(Ports(configured), Ports(repeated));
        var disabled = repeated.WithRds(new RdsConfig { Enabled = false }).WithPortBinding(17999, 17999);
        Assert.Equal(new[] { 17999 }, Ports(disabled));
        Observe("aws.rds.range-lifecycle", nameof(RdsRangeLifecycle), new
        {
            configured_env = Select(configured.Environments, "FLOCI_SERVICES_RDS_PROXY_BASE_PORT", "FLOCI_SERVICES_RDS_PROXY_MAX_PORT"),
            configured_ports = Ports(configured), disabled_enabled = disabled.Environments["FLOCI_SERVICES_RDS_ENABLED"],
            disabled_service_ports = Ports(disabled).Where(port => port != 17999).ToArray(), caller_port_preserved = Ports(disabled).Contains(17999),
        });
    }

    [Fact]
    public void LambdaScalarSettings()
    {
        var configured = new FlociBuilder(Image).WithLambda(new LambdaConfig { MemoryMb = 512, TimeoutSeconds = 17 });
        var replaced = configured.WithLambda(new LambdaConfig { MemoryMb = 768, TimeoutSeconds = 19 });
        var disabled = replaced.WithLambda(new LambdaConfig { Enabled = false });
        Assert.Equal("512", configured.Environments["FLOCI_SERVICES_LAMBDA_DEFAULT_MEMORY_MB"]);
        Assert.Equal("768", replaced.Environments["FLOCI_SERVICES_LAMBDA_DEFAULT_MEMORY_MB"]);
        Assert.DoesNotContain("FLOCI_SERVICES_LAMBDA_DEFAULT_MEMORY_MB", disabled.Environments.Keys);
        Observe("aws.lambda.scalar-settings", nameof(LambdaScalarSettings), new
        {
            configured_env = Select(configured.Environments, "FLOCI_SERVICES_LAMBDA_DEFAULT_MEMORY_MB", "FLOCI_SERVICES_LAMBDA_DEFAULT_TIMEOUT_SECONDS"),
            overridden_env = Select(replaced.Environments, "FLOCI_SERVICES_LAMBDA_DEFAULT_MEMORY_MB", "FLOCI_SERVICES_LAMBDA_DEFAULT_TIMEOUT_SECONDS"),
            disabled_enabled = disabled.Environments["FLOCI_SERVICES_LAMBDA_ENABLED"],
        });
    }

    [Fact]
    public void Ec2InlineCatalog() => Inline("aws.ec2.inline-catalog", nameof(Ec2InlineCatalog), "FLOCI_SERVICES_EC2_IMAGE_CATALOG_PATH", "/caller/catalog.json",
        (builder, content, path, enabled) => builder.WithEc2(new Ec2Config { Enabled = enabled, ImageCatalog = content, ImageCatalogFile = path }));

    [Fact]
    public void StepFunctionsInlineMock() => Inline("aws.stepfunctions.inline-mock", nameof(StepFunctionsInlineMock), "FLOCI_SERVICES_STEPFUNCTIONS_MOCK_CONFIG_FILE", "/caller/mock.json",
        (builder, content, path, enabled) => builder.WithStepFunctions(new StepFunctionsConfig { Enabled = enabled, MockConfig = content, MockConfigFile = path }));

    private static void Inline(string id, string test, string key, string callerPath, Func<FlociBuilder, string?, string?, bool, FlociBuilder> apply)
    {
        const string first = "{\"marker\":\"first\"}";
        const string replacement = "{\"marker\":\"replacement\"}";
        var initial = apply(new FlociBuilder(Image), first, null, true);
        var initialFile = Assert.Single(initial.EffectiveServiceResourceMappings);
        Assert.Equal(initial.Environments[key], initialFile.Key);
        Assert.Equal(first, Encoding.UTF8.GetString(initialFile.Value));
        var repeat = apply(initial, first, null, true);
        var replaced = apply(repeat, replacement, null, true);
        Assert.Equal(replacement, Encoding.UTF8.GetString(Assert.Single(replaced.EffectiveServiceResourceMappings).Value));
        var caller = apply(replaced, null, callerPath, true);
        var disabled = apply(replaced, replacement, null, false);
        Assert.Empty(caller.EffectiveServiceResourceMappings);
        Assert.Empty(disabled.EffectiveServiceResourceMappings);
        Observe(id, test, new
        {
            initial_content = Encoding.UTF8.GetString(initialFile.Value), initial_env_matches_file = initial.Environments[key] == initialFile.Key,
            repeat_files = repeat.EffectiveServiceResourceMappings.Count(), replacement_content = Encoding.UTF8.GetString(Assert.Single(replaced.EffectiveServiceResourceMappings).Value),
            replacement_files = replaced.EffectiveServiceResourceMappings.Count(), caller_path = caller.Environments[key], caller_files = caller.EffectiveServiceResourceMappings.Count(), disabled_files = disabled.EffectiveServiceResourceMappings.Count(),
        });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RawRangesDisableEnableMockAndCallerBindingsWin(bool rawFirst)
    {
        FlociBuilder Raw(FlociBuilder builder) => builder.WithEnvironment("FLOCI_SERVICES_RDS_PROXY_BASE_PORT", "17100").WithEnvironment("FLOCI_SERVICES_RDS_PROXY_MAX_PORT", "17101");
        var b = AwsTestBuilders.DisableAll(new FlociBuilder(Image));
        if (rawFirst) { b = Raw(b); }
        b = b.WithRds(new RdsConfig { ProxyBasePort = 17000, ProxyPortsCount = 3 });
        if (!rawFirst) { b = Raw(b); }
        Assert.Equal(new[] { 17100, 17101 }, Ports(b));
        Assert.Empty(Ports(b.WithEnvironment("FLOCI_SERVICES_RDS_ENABLED", "false")));
        Assert.Empty(Ports(b.WithEnvironment("FLOCI_SERVICES_RDS_MOCK", "true")));
        Assert.Null(b.WithEnvironment("FLOCI_SERVICES_RDS_MOCK", "true").DockerSocketMount());
        var caller = b.WithPortBinding(18001, 17100).WithPortBinding(17101, true).WithServiceSettings();
        Assert.Equal("18001", caller.ServicePortBindings["17100"]);
        Assert.Empty(caller.ServicePortBindings["17101"]);
        var reenabled = b.WithRds(new RdsConfig { Enabled = false, ProxyBasePort = 20000, ProxyPortsCount = 77 }).WithEnvironment("FLOCI_SERVICES_RDS_ENABLED", "true");
        Assert.Equal(new[] { 17100, 17101 }, Ports(reenabled));
        Assert.DoesNotContain(20000, Ports(reenabled));
    }

    [Fact]
    public void DisabledTypedCustomValuesAreNotUsedByRawReenable()
    {
        var ec2 = AwsTestBuilders.DisableAll(new FlociBuilder(Image)).WithEc2(new Ec2Config { Enabled = false, ImdsPort = 19169, AppPortRangeStart = 31000, AppPortsCount = 3 }).WithEnvironment("FLOCI_SERVICES_EC2_ENABLED", "true");
        Assert.Equal(new[] { 9169 }, Ports(ec2));
        var lambda = AwsTestBuilders.DisableAll(new FlociBuilder(Image)).WithLambda(new LambdaConfig { Enabled = false, RuntimeApiBasePort = 23000, RuntimeApiPortsCount = 3, ExposeRuntimePorts = true }).WithEnvironment("FLOCI_SERVICES_LAMBDA_ENABLED", "true");
        Assert.Empty(Ports(lambda));
        var rds = AwsTestBuilders.DisableAll(new FlociBuilder(Image)).WithRds(new RdsConfig { Enabled = false, ProxyBasePort = 24000, ProxyPortsCount = 3 }).WithEnvironment("FLOCI_SERVICES_RDS_ENABLED", "true").WithEnvironment("FLOCI_SERVICES_RDS_PROXY_BASE_PORT", "25000").WithEnvironment("FLOCI_SERVICES_RDS_PROXY_MAX_PORT", "25001");
        Assert.Equal(new[] { 25000, 25001 }, Ports(rds));
    }

    [Fact]
    public void InlineFilesSharingOneDestinationAreRejected()
    {
        var builder = new FlociBuilder(Image)
            .WithEc2(new Ec2Config { ImageCatalog = "images: []", ImageCatalogFile = "/tmp/shared" })
            .WithStepFunctions(new StepFunctionsConfig { MockConfig = "{}", MockConfigFile = "/tmp/shared" });
        var error = Assert.Throws<InvalidOperationException>(() => builder.EffectiveServiceResourceMappings.ToList());
        Assert.Contains("/tmp/shared", error.Message);
    }

    [Fact]
    public void Ec2NewCapacitiesAreOptInAndPortsFollowEffectiveSettings()
    {
        var legacy = new FlociBuilder(Image).WithEc2(new Ec2Config());
        Assert.DoesNotContain("FLOCI_SERVICES_EC2_MAX_PUBLISHED_PORTS_PER_INSTANCE", legacy.Environments.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_EC2_APP_PORT_RANGE_END", legacy.Environments.Keys);
        Assert.Equal(new[] { 9169 }, Ports(legacy));
        var explicitRange = legacy.WithEc2(new Ec2Config { AppPortRangeStart = 31000, AppPortsCount = 2 });
        Assert.Equal(new[] { 9169, 31000, 31001 }, Ports(explicitRange));
        Assert.Equal(new[] { 9169 }, Ports(explicitRange.WithEnvironment("FLOCI_SERVICES_EC2_PUBLISH_SECURITY_GROUP_PORTS", "false")));
        Assert.Empty(Ports(explicitRange.WithEnvironment("FLOCI_SERVICES_EC2_ENABLED", "false")));
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void ExplicitInlineDestinationsAndRawDisableOwnTheirFiles(bool ec2, bool rawFirst, bool samePath)
    {
        var generated = ec2 ? "/tmp/floci-ec2-image-catalog.yaml" : "/tmp/floci-sfn-mock-config.json";
        var key = ec2 ? "FLOCI_SERVICES_EC2_IMAGE_CATALOG_PATH" : "FLOCI_SERVICES_STEPFUNCTIONS_MOCK_CONFIG_FILE";
        var path = samePath ? generated : "/caller/file";
        var builder = new FlociBuilder(Image);
        if (rawFirst) { builder = builder.WithEnvironment(key, path); }
        builder = ec2 ? builder.WithEc2(new Ec2Config { ImageCatalog = "inline" }) : builder.WithStepFunctions(new StepFunctionsConfig { MockConfig = "inline" });
        if (!rawFirst) { builder = builder.WithEnvironment(key, path); }
        Assert.Equal(path, builder.Environments[key]);
        Assert.Empty(builder.EffectiveServiceResourceMappings);
        var typed = ec2 ? new FlociBuilder(Image).WithEc2(new Ec2Config { ImageCatalog = "inline" }) : new FlociBuilder(Image).WithStepFunctions(new StepFunctionsConfig { MockConfig = "inline" });
        Assert.Single(typed.EffectiveServiceResourceMappings);
        Assert.Empty(typed.WithEnvironment(ec2 ? "FLOCI_SERVICES_EC2_ENABLED" : "FLOCI_SERVICES_STEPFUNCTIONS_ENABLED", "false").EffectiveServiceResourceMappings);
    }

    [Fact]
    public void ExplicitHighestValidPortDoesNotEvaluateAnUnusedDefaultRange()
    {
        var rds = new FlociBuilder(Image).WithRds(new RdsConfig()).WithEnvironment("FLOCI_SERVICES_RDS_PROXY_BASE_PORT", "65535").WithEnvironment("FLOCI_SERVICES_RDS_PROXY_MAX_PORT", "65535");
        Assert.Equal(new[] { 65535 }, Ports(rds));
        var lambda = new FlociBuilder(Image).WithLambda(new LambdaConfig { ExposeRuntimePorts = true }).WithEnvironment("FLOCI_SERVICES_LAMBDA_RUNTIME_API_BASE_PORT", "65535").WithEnvironment("FLOCI_SERVICES_LAMBDA_RUNTIME_API_MAX_PORT", "65535");
        Assert.Equal(new[] { 65535 }, Ports(lambda));
        var ec2 = new FlociBuilder(Image).WithEc2(new Ec2Config()).WithEnvironment("FLOCI_SERVICES_EC2_APP_PORT_RANGE_START", "65535").WithEnvironment("FLOCI_SERVICES_EC2_APP_PORT_RANGE_END", "65535");
        Assert.Equal(new[] { 9169, 65535 }, Ports(ec2));
    }

    private static Dictionary<string, string> Select(IReadOnlyDictionary<string, string> env, params string[] keys) => keys.ToDictionary(key => key, key => env[key]);
    private static void Observe(string id, string test, object observed)
    {
        var output = Environment.GetEnvironmentVariable("BEHAVIOR_RESULTS");
        if (string.IsNullOrEmpty(output)) { return; }
        lock (ObservationLock)
        {
            Observations.Add(new { case_id = id, tier = "unit", test_id = typeof(BehaviorLifecycleTest).FullName + "." + test, status = "pass", observed });
            File.WriteAllText(output, JsonSerializer.Serialize(new
            {
                schema = 1, language = "dotnet", input_sha256 = Environment.GetEnvironmentVariable("BEHAVIOR_INPUT_SHA256"),
                contract_sha256 = Environment.GetEnvironmentVariable("BEHAVIOR_CONTRACT_SHA256"), results = Observations,
            }));
        }
    }
}
