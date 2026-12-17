using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Event Hubs emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs its brokers in sibling containers. It is not mocked by default, so it needs the Docker socket unless mocked.
/// Apply via <see cref="FlociAzBuilder.WithEventHub(EventHubConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record EventHubConfig : AzMockableServiceConfig
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EventHubConfig" /> class.
    /// </summary>
    public EventHubConfig()
        : base(mockedByDefault: false)
    {
    }

    /// <summary>Gets the published AMQP port. Use zero for Docker to allocate a free port.</summary>
    public int AmqpPort { get; init; } = 5672;

    /// <summary>Gets the published AMQP TLS port. Use zero for Docker to allocate a free port.</summary>
    public int AmqpTlsPort { get; init; } = 5671;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "AMQP_PORT"] = AmqpPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "AMQP_TLS_PORT"] = AmqpTlsPort.ToString(CultureInfo.InvariantCulture);
    }

    /// <inheritdoc />
    protected override string ServiceKey => "EVENT_HUB";
}
