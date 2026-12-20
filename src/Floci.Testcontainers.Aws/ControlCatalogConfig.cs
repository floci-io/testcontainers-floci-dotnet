using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CONTROLCATALOG service.</summary>
[PublicAPI]
public sealed record ControlCatalogConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "CONTROLCATALOG";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
