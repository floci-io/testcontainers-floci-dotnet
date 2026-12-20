using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's TIMESTREAM_INFLUXDB service.</summary>
/// <remarks>
/// The default allocation range contains ten ports, matching the Java Testcontainers module.
/// Increase the corresponding count to test more concurrent resources; emulator server defaults
/// can be wider. This module deliberately emits the selected inclusive maximum.
/// </remarks>
[PublicAPI]
public sealed record TimestreamInfluxDbConfig : FlociServiceConfig
{
    /// <summary>Gets the mock setting.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "influxdb:2.7";

    /// <summary>Gets the host port base setting.</summary>
    public int HostPortBase { get; init; } = 8086;

    /// <summary>Gets the configured range size.</summary>
    public int HostPortsCount { get; init; } = 10;

    /// <summary>Gets the readiness timeout seconds setting.</summary>
    public int ReadinessTimeoutSeconds { get; init; } = 120;

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "TIMESTREAM_INFLUXDB";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "HOST_PORT_BASE"] = HostPortBase.ToString(CultureInfo.InvariantCulture);
        env[prefix + "READINESS_TIMEOUT_SECONDS"] = ReadinessTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "HOST_PORT_MAX"] = PortRange.Maximum(HostPortBase, HostPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
