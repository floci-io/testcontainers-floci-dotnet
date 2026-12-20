using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's AMAZONMQ service.</summary>
/// <remarks>
/// The default allocation range contains ten ports, matching the Java Testcontainers module.
/// Increase the corresponding count to test more concurrent resources; emulator server defaults
/// can be wider. This module deliberately emits the selected inclusive maximum.
/// </remarks>
[PublicAPI]
public sealed record AmazonMqConfig : FlociServiceConfig
{
    /// <summary>Gets the mock setting.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "rabbitmq:3-management";

    /// <summary>Gets the amqp host port base setting.</summary>
    public int AmqpHostPortBase { get; init; } = 5672;

    /// <summary>Gets the configured range size.</summary>
    public int AmqpHostPortsCount { get; init; } = 10;

    /// <summary>Gets the console host port base setting.</summary>
    public int ConsoleHostPortBase { get; init; } = 15672;

    /// <summary>Gets the configured range size.</summary>
    public int ConsoleHostPortsCount { get; init; } = 10;

    /// <inheritdoc />
    protected override string ServiceKey => "AMAZONMQ";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "AMQP_HOST_PORT_BASE"] = AmqpHostPortBase.ToString(CultureInfo.InvariantCulture);
        env[prefix + "CONSOLE_HOST_PORT_BASE"] = ConsoleHostPortBase.ToString(CultureInfo.InvariantCulture);
        env[prefix + "AMQP_HOST_PORT_MAX"] = PortRange.Maximum(AmqpHostPortBase, AmqpHostPortsCount).ToString(CultureInfo.InvariantCulture);
        env[prefix + "CONSOLE_HOST_PORT_MAX"] = PortRange.Maximum(ConsoleHostPortBase, ConsoleHostPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
