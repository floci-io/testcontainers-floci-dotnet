using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's CONTAINER_APPS service.</summary>
[PublicAPI]
public sealed record ContainerAppsConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public ContainerAppsConfig() : base(mockedByDefault: true) { }

    /// <summary>Gets the dns suffix setting.</summary>
    public string DnsSuffix { get; init; } = "azurecontainerapps.io";

    /// <summary>Gets the ingress timeout seconds setting.</summary>
    public int IngressTimeoutSeconds { get; init; } = 60;

    /// <inheritdoc />
    protected override string ServiceKey => "CONTAINER_APPS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DNS_SUFFIX"] = DnsSuffix;
        env[prefix + "INGRESS_TIMEOUT_SECONDS"] = IngressTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
