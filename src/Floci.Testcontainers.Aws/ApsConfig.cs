using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's APS service.</summary>
[PublicAPI]
public sealed record ApsConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "APS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
