using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SERVICECATALOG service.</summary>
[PublicAPI]
public sealed record ServiceCatalogConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "SERVICECATALOG";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
