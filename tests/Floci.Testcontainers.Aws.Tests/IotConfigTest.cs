using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class IotConfigTest
{
    [Fact]
    public void ListenerPortSelectionUsesFinalOverridesAndTlsState()
    {
        var config = new IotConfig();
        var env = new Dictionary<string, string> { ["FLOCI_SERVICES_IOT_MQTT_PORT"] = "11883" };
        Assert.Equal(new[] { 11883 }, config.RandomHostPorts(env));
        env["FLOCI_TLS_ENABLED"] = "true";
        env["FLOCI_SERVICES_IOT_MQTT_TLS_PORT"] = "18883";
        Assert.Equal(new[] { 11883, 18883 }, config.RandomHostPorts(env));
        env["FLOCI_SERVICES_IOT_MQTT_ENABLED"] = "false";
        Assert.Empty(config.RandomHostPorts(env));
        Assert.Empty(FlociServiceConfigs.Empty.With(config with { Enabled = false }).RandomHostPorts(env));
    }
}
