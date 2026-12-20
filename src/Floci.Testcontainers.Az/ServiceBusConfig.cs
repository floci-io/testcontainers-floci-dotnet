using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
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
    /// <summary>Initializes the mocked Service Bus defaults.</summary>
    public ServiceBusConfig() : base(mockedByDefault: true) { }

    /// <summary>Gets the start on boot setting.</summary>
    public bool StartOnBoot { get; init; } = false;

    /// <summary>Gets the topology file setting.</summary>
    public string? TopologyFile { get; init; }

    /// <summary>Gets the AmqpPort host port; zero lets Docker allocate an available port.</summary>
    public int AmqpPort { get; init; } = 5673;

    /// <summary>Gets the AmqpTlsPort host port; zero lets Docker allocate an available port.</summary>
    public int AmqpTlsPort { get; init; } = 5674;

    /// <summary>Gets the artemis image setting.</summary>
    public string ArtemisImage
    {
        get => _artemisImage;
        init { _artemisImage = value; _artemisImageExplicit = true; }
    }

    private string _artemisImage = "apache/artemis:2.57.0";
    private bool _artemisImageExplicit;

    /// <summary>Gets the max delivery count setting.</summary>
    public int MaxDeliveryCount { get; init; } = 10;

    /// <summary>Gets the lock duration seconds setting.</summary>
    public long LockDurationSeconds { get; init; } = 60;

    /// <summary>Gets inline JSON to copy into the emulator before startup.</summary>
    /// <remarks>An explicit WithEnvironment destination belongs to the caller and suppresses this generated copy,
    /// including when the explicit path equals the generated one. Map or copy that file explicitly.</remarks>
    public string? Topology { get; init; }

    internal string? ResolvedFile => TopologyFile ?? (Topology is not null ? "/tmp/floci-az-servicebus-topology.json" : null);

    /// <inheritdoc />
    internal override string ResourceEnvironmentKey => "FLOCI_AZ_SERVICES_SERVICE_BUS_TOPOLOGY_FILE";

    /// <inheritdoc />
    internal override IReadOnlyDictionary<string, byte[]> ResourceMappings => Topology is null
        ? new Dictionary<string, byte[]>()
        : new Dictionary<string, byte[]> { [ResolvedFile!] = Encoding.UTF8.GetBytes(Topology) };

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
            _artemisImageExplicit ? EnvPrefix + "ARTEMIS_IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

    /// <inheritdoc />
    protected override string ServiceKey => "SERVICE_BUS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "START_ON_BOOT"] = StartOnBoot ? "true" : "false";
        if (ResolvedFile is not null)
        {
            env[prefix + "TOPOLOGY_FILE"] = ResolvedFile;
        }
        env[prefix + "AMQP_PORT"] = AmqpPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "AMQP_TLS_PORT"] = AmqpTlsPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "ARTEMIS_IMAGE"] = ArtemisImage;
        env[prefix + "MAX_DELIVERY_COUNT"] = MaxDeliveryCount.ToString(CultureInfo.InvariantCulture);
        env[prefix + "LOCK_DURATION_SECONDS"] = LockDurationSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
