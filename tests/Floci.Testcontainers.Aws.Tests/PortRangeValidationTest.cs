using System;
using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class PortRangeValidationTest
{
    public static IEnumerable<object[]> Ranges() => new object[][]
    {
        new object[] { new AmazonMqConfig(), "AmqpHostPortBase", "AmqpHostPortsCount" },
        new object[] { new AmazonMqConfig(), "ConsoleHostPortBase", "ConsoleHostPortsCount" },
        new object[] { new EcrConfig(), "RegistryBasePort", "RegistryPortsCount" },
        new object[] { new EksConfig(), "ApiServerBasePort", "ApiServerPortsCount" },
        new object[] { new ElastiCacheConfig(), "ProxyBasePort", "ProxyPortsCount" },
        new object[] { new LambdaConfig(), "RuntimeApiBasePort", "RuntimeApiPortsCount" },
        new object[] { new MemoryDbConfig(), "ProxyBasePort", "ProxyPortsCount" },
        new object[] { new MwaaConfig(), "ProxyBasePort", "ProxyPortsCount" },
        new object[] { new NeptuneConfig(), "ProxyBasePort", "ProxyPortsCount" },
        new object[] { new OpenSearchConfig(), "ProxyBasePort", "ProxyPortsCount" },
        new object[] { new RdsConfig(), "ProxyBasePort", "ProxyPortsCount" },
        new object[] { new TimestreamInfluxDbConfig(), "HostPortBase", "HostPortsCount" },
    };

    [Theory]
    [MemberData(nameof(Ranges))]
    public void RejectsEmptyNegativeOutOfRangeAndOverflowingRanges(FlociServiceConfig config, string first, string count)
    {
        foreach (var values in new[] { (1, 0), (1, -1), (0, 1), (65536, 1), (65535, 2), (int.MaxValue, int.MaxValue), (1, int.MaxValue) })
        {
            config.GetType().GetProperty(first)!.SetValue(config, values.Item1);
            config.GetType().GetProperty(count)!.SetValue(config, values.Item2);
            Assert.Throws<ArgumentOutOfRangeException>(() => config.BuildEnvironment());
            Assert.Single((config with { Enabled = false }).BuildEnvironment());
        }
        config.GetType().GetProperty(first)!.SetValue(config, 65535);
        config.GetType().GetProperty(count)!.SetValue(config, 1);
        Assert.NotEmpty(config.BuildEnvironment());
    }
}
