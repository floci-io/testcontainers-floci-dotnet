using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Service Bus emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs its broker in a sibling container. It is mocked by default, so it needs the Docker socket only when the mock is switched off.
/// Apply via <see cref="FlociAzBuilder.WithServiceBus(ServiceBusConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record ServiceBusConfig : AzMockableServiceConfig
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceBusConfig" /> class.
    /// </summary>
    public ServiceBusConfig()
        : base(mockedByDefault: true)
    {
    }

    /// <summary>Gets the published AMQP port. Use zero for Docker to allocate a free port.</summary>
    public int AmqpPort { get; init; } = 5673;

    /// <summary>Gets the published AMQP TLS port. Use zero for Docker to allocate a free port.</summary>
    public int AmqpTlsPort { get; init; } = 5674;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "AMQP_PORT"] = AmqpPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "AMQP_TLS_PORT"] = AmqpTlsPort.ToString(CultureInfo.InvariantCulture);
    }

    /// <inheritdoc />
    protected override string ServiceKey => "SERVICE_BUS";
}
