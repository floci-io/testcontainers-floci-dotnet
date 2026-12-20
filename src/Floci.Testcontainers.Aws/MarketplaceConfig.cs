using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's MARKETPLACE service.</summary>
[PublicAPI]
public sealed record MarketplaceConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "MARKETPLACE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
