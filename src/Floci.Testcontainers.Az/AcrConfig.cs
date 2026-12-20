using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Container Registry emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs registries in a sibling container. It is not mocked by default, so it needs the Docker socket unless mocked.
/// Apply via <see cref="FlociAzBuilder.WithAcr(AcrConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record AcrConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public AcrConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage
    {
        get => _defaultImage;
        init { _defaultImage = value; _defaultImageExplicit = true; }
    }

    private string _defaultImage = "registry:2";
    private bool _defaultImageExplicit;

    /// <summary>Gets the base port setting.</summary>
    public int BasePort { get; init; } = 5000;

    /// <summary>Gets the number of ports in the inclusive range. Defaults to 10.</summary>
    public int PortsCount { get; init; } = 10;

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
            _defaultImageExplicit ? EnvPrefix + "DEFAULT_IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

    /// <inheritdoc />
    protected override string ServiceKey => "ACR";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "BASE_PORT"] = BasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "MAX_PORT"] = PortRange.Maximum(BasePort, PortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
