using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's AKS service.</summary>
[PublicAPI]
public sealed record AksConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public AksConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "rancher/k3s:latest";

    /// <summary>Gets the api server base port setting.</summary>
    public int ApiServerBasePort { get; init; } = 6443;

    /// <summary>Gets the  setting.</summary>
    public int ApiServerPortsCount { get; init; } = 10;

    /// <summary>Gets the keep running on shutdown setting.</summary>
    public bool KeepRunningOnShutdown { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "AKS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "API_SERVER_BASE_PORT"] = ApiServerBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "KEEP_RUNNING_ON_SHUTDOWN"] = KeepRunningOnShutdown ? "true" : "false";
        env[prefix + "API_SERVER_MAX_PORT"] = (ApiServerBasePort + ApiServerPortsCount - 1).ToString(CultureInfo.InvariantCulture);
    }
}
