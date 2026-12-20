using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's ACI service.</summary>
[PublicAPI]
public sealed record AciConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public AciConfig() : base(mockedByDefault: true) { }

    /// <summary>Gets the base port setting.</summary>
    public int BasePort { get; init; } = 7500;

    /// <summary>Gets the  setting.</summary>
    public int PortsCount { get; init; } = 10;

    /// <inheritdoc />
    protected override string ServiceKey => "ACI";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "BASE_PORT"] = BasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "MAX_PORT"] = (BasePort + PortsCount - 1).ToString(CultureInfo.InvariantCulture);
    }
}
