using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's APPINTEGRATIONS service.</summary>
[PublicAPI]
public sealed record AppIntegrationsConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "APPINTEGRATIONS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
