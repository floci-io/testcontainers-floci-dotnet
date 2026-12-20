using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Container Instances emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service starts each container group as real containers. It is mocked by default, so it needs the Docker socket only when the mock is switched off.
/// Apply via <see cref="FlociAzBuilder.WithAci(AciConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record AciConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public AciConfig() : base(mockedByDefault: true) { }

    /// <summary>Gets the base port setting.</summary>
    public int BasePort { get; init; } = 7500;

    /// <summary>Gets the number of ports in the inclusive range. Defaults to 10.</summary>
    public int PortsCount { get; init; } = 10;

    /// <inheritdoc />
    protected override string ServiceKey => "ACI";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "BASE_PORT"] = BasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "MAX_PORT"] = PortRange.Maximum(BasePort, PortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
