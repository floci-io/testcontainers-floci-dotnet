using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's EVENT_HUB service.</summary>
[PublicAPI]
public sealed record EventHubConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the nonmock Event Hub defaults.</summary>
    public EventHubConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default namespace setting.</summary>
    public string DefaultNamespace { get; init; } = "emulatorNs1";

    /// <summary>Gets the entities setting.</summary>
    public string Entities { get; init; } = "eh1:4";

    /// <summary>Gets the amqp port setting.</summary>
    public int AmqpPort { get; init; } = 5672;

    /// <summary>Gets the amqp tls port setting.</summary>
    public int AmqpTlsPort { get; init; } = 5671;

    /// <summary>Gets the kafka enabled setting.</summary>
    public bool KafkaEnabled { get; init; } = false;

    /// <summary>Gets the kafka port setting.</summary>
    public int KafkaPort { get; init; } = 9093;

    /// <summary>Gets the artemis image setting.</summary>
    public string ArtemisImage { get; init; } = "apache/artemis:2.57.0";

    /// <summary>Gets the redpanda image setting.</summary>
    public string RedpandaImage { get; init; } = "redpandadata/redpanda:latest";

    /// <summary>Gets the consumer groups setting.</summary>
    public string ConsumerGroups { get; init; } = "$Default,my-consumer-group";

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
