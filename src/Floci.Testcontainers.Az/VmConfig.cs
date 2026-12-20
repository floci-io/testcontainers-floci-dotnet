using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's VM service.</summary>
[PublicAPI]
public sealed record VmConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public VmConfig() : base(mockedByDefault: true) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "ubuntu:22.04";

    /// <inheritdoc />
    protected override string ServiceKey => "VM";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
    }
}
