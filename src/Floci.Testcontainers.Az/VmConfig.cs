using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Virtual Machines emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each virtual machine as a container. It is mocked by default, so it needs the Docker socket only when the mock is switched off.
/// Apply via <see cref="FlociAzBuilder.WithVm(VmConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record VmConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public VmConfig() : base(mockedByDefault: true) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage
    {
        get => _defaultImage;
        init { _defaultImage = value; _defaultImageExplicit = true; }
    }

    private string _defaultImage = "ubuntu:22.04";
    private bool _defaultImageExplicit;

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
            _defaultImageExplicit ? EnvPrefix + "DEFAULT_IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

    /// <inheritdoc />
    protected override string ServiceKey => "VM";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
    }
}
