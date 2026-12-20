using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Managed Service for Apache Kafka emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each cluster as a Redpanda sibling container, so it needs the Docker socket unless <see cref="GcpMockableServiceConfig.Mock" /> is set.
/// Apply via <see cref="FlociGcpBuilder.WithKafka(KafkaConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record KafkaConfig : GcpMockableServiceConfig
{
    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "redpandadata/redpanda:latest";

    /// <summary>Gets the connect image setting.</summary>
    public string ConnectImage { get; init; } = "apache/kafka:4.3.1";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "KAFKA";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "CONNECT_IMAGE"] = ConnectImage;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
    }
}
