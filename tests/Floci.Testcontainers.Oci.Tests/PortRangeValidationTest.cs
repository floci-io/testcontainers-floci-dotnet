using System;
using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Oci.Tests;

public sealed class PortRangeValidationTest
{
    public static IEnumerable<object[]> Ranges() => new object[][]
    {
        new object[] { new OciFunctionsConfig(), "ServerBasePort", "ServerPortsCount" },
        new object[] { new OkeConfig(), "ApiServerBasePort", "ApiServerPortsCount" },
        new object[] { new PsqlConfig(), "BasePort", "PortsCount" },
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
