using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's MEMORYDB service.</summary>
/// <remarks>
/// The default allocation range contains ten ports, matching the Java Testcontainers module.
/// Increase the corresponding count to test more concurrent resources; emulator server defaults
/// can be wider. This module deliberately emits the selected inclusive maximum.
/// </remarks>
[PublicAPI]
public sealed record MemoryDbConfig : FlociServiceConfig
{
    /// <summary>Gets the mock setting.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets the proxy base port setting.</summary>
    public int ProxyBasePort { get; init; } = 6400;

    /// <summary>Gets the configured range size.</summary>
    public int ProxyPortsCount { get; init; } = 10;

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "valkey/valkey:8";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "MEMORYDB";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    internal override IReadOnlyCollection<int> FixedHostPorts => PortRange.Ports(ProxyBasePort, ProxyPortsCount);

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "PROXY_BASE_PORT"] = ProxyBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "PROXY_MAX_PORT"] = PortRange.Maximum(ProxyBasePort, ProxyPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
