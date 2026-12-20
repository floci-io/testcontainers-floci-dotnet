using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
    /// <summary>Initializes the nonmock Event Hub defaults.</summary>
    public EventHubConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default namespace setting.</summary>
    public string DefaultNamespace { get; init; } = "emulatorNs1";

    /// <summary>Gets the entities setting.</summary>
    public string Entities { get; init; } = "eh1:4";

    /// <summary>Gets the AmqpPort host port; zero lets Docker allocate an available port.</summary>
    public int AmqpPort { get; init; } = 5672;

    /// <summary>Gets the AmqpTlsPort host port; zero lets Docker allocate an available port.</summary>
    public int AmqpTlsPort { get; init; } = 5671;

    /// <summary>Gets the kafka enabled setting.</summary>
    public bool KafkaEnabled { get; init; } = false;

    /// <summary>Gets the kafka port setting.</summary>
    public int KafkaPort { get; init; } = 9093;

    /// <summary>Gets the artemis image setting.</summary>
    public string ArtemisImage
    {
        get => _artemisImage;
        init { _artemisImage = value; _artemisImageExplicit = true; }
    }

    private string _artemisImage = "apache/artemis:2.57.0";
    private bool _artemisImageExplicit;

    /// <summary>Gets the redpanda image setting.</summary>
    public string RedpandaImage
    {
        get => _redpandaImage;
        init { _redpandaImage = value; _redpandaImageExplicit = true; }
    }

    private string _redpandaImage = "redpandadata/redpanda:latest";
    private bool _redpandaImageExplicit;

    /// <summary>Gets the consumer groups setting.</summary>
    public string ConsumerGroups { get; init; } = "$Default,my-consumer-group";

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
            _artemisImageExplicit ? EnvPrefix + "ARTEMIS_IMAGE" : null,
            _redpandaImageExplicit ? EnvPrefix + "REDPANDA_IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

    /// <inheritdoc />
    protected override string ServiceKey => "EVENT_HUB";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_NAMESPACE"] = DefaultNamespace;
        env[prefix + "ENTITIES"] = Entities;
        env[prefix + "AMQP_PORT"] = AmqpPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "AMQP_TLS_PORT"] = AmqpTlsPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "KAFKA_ENABLED"] = KafkaEnabled ? "true" : "false";
        env[prefix + "KAFKA_PORT"] = KafkaPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "ARTEMIS_IMAGE"] = ArtemisImage;
        env[prefix + "REDPANDA_IMAGE"] = RedpandaImage;
        env[prefix + "CONSUMER_GROUPS"] = ConsumerGroups;
    }
}
