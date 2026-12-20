using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's GLOBALACCELERATOR service.</summary>
[PublicAPI]
public sealed record GlobalAcceleratorConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "GLOBALACCELERATOR";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
