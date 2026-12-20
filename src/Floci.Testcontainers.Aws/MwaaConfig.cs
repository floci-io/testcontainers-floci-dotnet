using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's MWAA service.</summary>
/// <remarks>
/// The default allocation range contains ten ports, matching the Java Testcontainers module.
/// Increase the corresponding count to test more concurrent resources; emulator server defaults
/// can be wider. This module deliberately emits the selected inclusive maximum.
/// </remarks>
[PublicAPI]
public sealed record MwaaConfig : FlociServiceConfig
{
    /// <summary>Gets the mock setting.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets the default postgres image setting.</summary>
    public string DefaultPostgresImage { get; init; } = "postgres:16-alpine";

    /// <summary>Gets the supported versions setting.</summary>
    public IReadOnlyList<string>? SupportedVersions { get; init; }

    /// <summary>Gets the default version setting.</summary>
    public string DefaultVersion { get; init; } = "2.10.5";

    /// <summary>Gets the proxy base port setting.</summary>
    public int ProxyBasePort { get; init; } = 8700;

    /// <summary>Gets the configured range size.</summary>
    public int ProxyPortsCount { get; init; } = 10;

    /// <summary>Gets the data path setting.</summary>
    public string DataPath { get; init; } = "./data/mwaa";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <summary>Gets the dag sync interval seconds setting.</summary>
    public int DagSyncIntervalSeconds { get; init; } = 30;

    /// <summary>Gets the install requirements setting.</summary>
    public bool InstallRequirements { get; init; } = true;

    /// <inheritdoc />
    protected override string ServiceKey => "MWAA";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    internal override IReadOnlyCollection<int> FixedHostPorts => PortRange.Ports(ProxyBasePort, ProxyPortsCount);

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "DEFAULT_POSTGRES_IMAGE"] = DefaultPostgresImage;
        if (SupportedVersions is not null)
        {
            env[prefix + "SUPPORTED_VERSIONS"] = String.Join(",", SupportedVersions);
        }
        env[prefix + "DEFAULT_VERSION"] = DefaultVersion;
        env[prefix + "PROXY_BASE_PORT"] = ProxyBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DATA_PATH"] = DataPath;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "DAG_SYNC_INTERVAL_SECONDS"] = DagSyncIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "INSTALL_REQUIREMENTS"] = InstallRequirements ? "true" : "false";
        env[prefix + "PROXY_MAX_PORT"] = PortRange.Maximum(ProxyBasePort, ProxyPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
