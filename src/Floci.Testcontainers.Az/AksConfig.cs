using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Kubernetes Service (AKS) emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each cluster as a k3s sibling container. It is not mocked by default, so it needs the Docker socket unless mocked.
/// Apply via <see cref="FlociAzBuilder.WithAks(AksConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record AksConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public AksConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage
    {
        get => _defaultImage;
        init { _defaultImage = value; _defaultImageExplicit = true; }
    }

    private string _defaultImage = "rancher/k3s:latest";
    private bool _defaultImageExplicit;

    /// <summary>Gets the api server base port setting.</summary>
    public int ApiServerBasePort { get; init; } = 6443;

    /// <summary>Gets the number of ports in the inclusive range. Defaults to 10.</summary>
    public int ApiServerPortsCount { get; init; } = 10;

    /// <summary>Gets the keep running on shutdown setting.</summary>
    public bool KeepRunningOnShutdown { get; init; } = false;

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
            _defaultImageExplicit ? EnvPrefix + "DEFAULT_IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

    /// <inheritdoc />
    protected override string ServiceKey => "AKS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "API_SERVER_BASE_PORT"] = ApiServerBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "KEEP_RUNNING_ON_SHUTDOWN"] = KeepRunningOnShutdown ? "true" : "false";
        env[prefix + "API_SERVER_MAX_PORT"] = PortRange.Maximum(ApiServerBasePort, ApiServerPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
