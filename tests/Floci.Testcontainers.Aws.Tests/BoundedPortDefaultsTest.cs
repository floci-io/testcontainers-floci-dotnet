using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class BoundedPortDefaultsTest
{
    [Fact]
    public void NewRangesMatchThePinnedJavaTestcontainersDefaults()
    {
        Assert.Equal("5681", new AmazonMqConfig().BuildEnvironment()["FLOCI_SERVICES_AMAZONMQ_AMQP_HOST_PORT_MAX"]);
        Assert.Equal("15681", new AmazonMqConfig().BuildEnvironment()["FLOCI_SERVICES_AMAZONMQ_CONSOLE_HOST_PORT_MAX"]);
        Assert.Equal("6409", new MemoryDbConfig().BuildEnvironment()["FLOCI_SERVICES_MEMORYDB_PROXY_MAX_PORT"]);
        Assert.Equal("8709", new MwaaConfig().BuildEnvironment()["FLOCI_SERVICES_MWAA_PROXY_MAX_PORT"]);
        Assert.Equal("8095", new TimestreamInfluxDbConfig().BuildEnvironment()["FLOCI_SERVICES_TIMESTREAM_INFLUXDB_HOST_PORT_MAX"]);
    }
    [Fact]
    public void DsqlPublishesItsEmulatorListenerUsingFinalCallerSettings()
    {
        var config = new DsqlConfig { Port = 15435 };
        var env = new Dictionary<string, string>(config.BuildEnvironment());
        Assert.Equal(new[] { 15435 }, config.RandomHostPorts(env));
        env["FLOCI_SERVICES_DSQL_PORT"] = "25435";
        Assert.Equal(new[] { 25435 }, config.RandomHostPorts(env));
        env["FLOCI_SERVICES_DSQL_MOCK"] = "true";
        Assert.Empty(config.RandomHostPorts(env));
        env["FLOCI_SERVICES_DSQL_MOCK"] = "false";
        env["FLOCI_SERVICES_DSQL_ENABLED"] = "false";
        Assert.Empty(config.RandomHostPorts(env));
    }
}
