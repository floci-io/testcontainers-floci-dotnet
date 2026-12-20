using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's RAM service.</summary>
[PublicAPI]
public sealed record RamConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "RAM";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
