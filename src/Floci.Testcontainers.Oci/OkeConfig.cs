using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Oci;

/// <summary>
/// Configuration for Floci's Kubernetes Engine (OKE) emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each cluster as a k3s sibling container, so it needs the Docker socket unless <see cref="OciMockableServiceConfig.Mock" /> is set.
/// Apply via <see cref="FlociOciBuilder.WithOke(OkeConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record OkeConfig : OciMockableServiceConfig
{
    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "rancher/k3s:v1.30.1-k3s1";

    /// <summary>Gets the api server base port setting.</summary>
    public int ApiServerBasePort { get; init; } = 6443;

    /// <summary>Gets the configured range size.</summary>
    public int ApiServerPortsCount { get; init; } = 10;

    /// <summary>Gets the kubeconfig auth setting.</summary>
    public OkeKubeconfigAuth KubeconfigAuth { get; init; } = OkeKubeconfigAuth.Exec;

    /// <summary>Gets the endpoint mode setting.</summary>
    public OkeEndpointMode EndpointMode { get; init; } = OkeEndpointMode.Host;

    /// <summary>Gets the ready timeout seconds setting.</summary>
    public int ReadyTimeoutSeconds { get; init; } = 300;

    /// <inheritdoc />
    protected override string ServiceKey => "OKE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "API_SERVER_BASE_PORT"] = ApiServerBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "KUBECONFIG_AUTH"] = KubeconfigAuth.ToString().ToLowerInvariant();
        env[prefix + "ENDPOINT_MODE"] = EndpointMode.ToString().ToLowerInvariant();
        env[prefix + "READY_TIMEOUT_SECONDS"] = ReadyTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "API_SERVER_MAX_PORT"] = PortRange.Maximum(ApiServerBasePort, ApiServerPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
