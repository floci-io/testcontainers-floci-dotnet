using System;
using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Oci.Tests;

public sealed class TypedSettingsParityTest
{
    public static IEnumerable<object[]> Settings() => new object[][]
    {
        new object[] { new OciFunctionsConfig(), "ServerImage", "custom-value", "SERVER_IMAGE", "custom-value" },
        new object[] { new OciFunctionsConfig(), "ServerBasePort", 37, "SERVER_BASE_PORT", "37" },
        new object[] { new OciFunctionsConfig(), "StartupTimeoutSeconds", 37, "STARTUP_TIMEOUT_SECONDS", "37" },
        new object[] { new OkeConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
        new object[] { new OkeConfig(), "ApiServerBasePort", 37, "API_SERVER_BASE_PORT", "37" },
        new object[] { new OkeConfig(), "ReadyTimeoutSeconds", 37, "READY_TIMEOUT_SECONDS", "37" },
        new object[] { new PsqlConfig(), "Image", "custom-value", "IMAGE", "custom-value" },
        new object[] { new PsqlConfig(), "BasePort", 37, "BASE_PORT", "37" },
        new object[] { new PsqlConfig(), "ReadyTimeoutSeconds", 37, "READY_TIMEOUT_SECONDS", "37" },
    };

    [Theory]
    [MemberData(nameof(Settings))]
    public void NonDefaultPropertyFlowsThroughPublicBuilderAndReplacementRemovesIt(FlociServiceConfig config, string property, object value, string setting, string expected)
    {
        config.GetType().GetProperty(property)!.SetValue(config, value);
        var name = config.GetType().Name.Replace("Config", "");
        if (name.StartsWith("Oci", StringComparison.Ordinal)) { name = name.Substring("Oci".Length); }
        var method = typeof(FlociOciBuilder).GetMethod("With" + name, new[] { config.GetType() })!;
        var builder = (FlociOciBuilder)method.Invoke(new FlociOciBuilder("floci/floci-oci:latest"), new object[] { config })!;
        var key = config.EnvPrefix + setting;
        Assert.Equal(expected, builder.Environments[key]);
        var disabled = config with { Enabled = false };
        var replaced = (FlociOciBuilder)method.Invoke(builder, new object[] { disabled })!;
        Assert.DoesNotContain(key, replaced.Environments.Keys);
        var explicitValue = builder.WithEnvironment(key, "caller");
        Assert.Equal("caller", explicitValue.Environments[key]);
    }
}
