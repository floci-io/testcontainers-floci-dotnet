using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's DETECTIVE service.</summary>
[PublicAPI]
public sealed record DetectiveConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "DETECTIVE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
