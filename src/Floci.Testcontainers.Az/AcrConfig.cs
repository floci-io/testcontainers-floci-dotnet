using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's ACR service.</summary>
[PublicAPI]
public sealed record AcrConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public AcrConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "registry:2";

    /// <summary>Gets the base port setting.</summary>
    public int BasePort { get; init; } = 5000;

    /// <summary>Gets the  setting.</summary>
    public int PortsCount { get; init; } = 10;

    /// <inheritdoc />
    protected override string ServiceKey => "ACR";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "BASE_PORT"] = BasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "MAX_PORT"] = (BasePort + PortsCount - 1).ToString(CultureInfo.InvariantCulture);
    }
}
