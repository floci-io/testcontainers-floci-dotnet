using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's INSPECTOR2 service.</summary>
[PublicAPI]
public sealed record Inspector2Config : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "INSPECTOR2";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
