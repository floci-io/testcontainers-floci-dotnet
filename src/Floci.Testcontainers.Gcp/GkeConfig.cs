using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Google Kubernetes Engine (GKE) emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each cluster as a k3s sibling container, so it needs the Docker socket unless <see cref="GcpMockableServiceConfig.Mock" /> is set.
/// Apply via <see cref="FlociGcpBuilder.WithGke(GkeConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record GkeConfig : GcpMockableServiceConfig
{
    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "rancher/k3s:latest";

    /// <summary>Gets the api server base port setting.</summary>
    public int ApiServerBasePort { get; init; } = 6550;

    /// <summary>Gets the number of ports in the inclusive range. Defaults to 10.</summary>
    public int ApiServerPortsCount { get; init; } = 10;

    /// <summary>Gets the keep running on shutdown setting.</summary>
    public bool KeepRunningOnShutdown { get; init; } = false;

    /// <summary>Gets the endpoint mode setting.</summary>
    public string EndpointMode { get; init; } = "host";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "GKE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "API_SERVER_BASE_PORT"] = ApiServerBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "KEEP_RUNNING_ON_SHUTDOWN"] = KeepRunningOnShutdown ? "true" : "false";
        env[prefix + "ENDPOINT_MODE"] = EndpointMode;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "API_SERVER_MAX_PORT"] = PortRange.Maximum(ApiServerBasePort, ApiServerPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
