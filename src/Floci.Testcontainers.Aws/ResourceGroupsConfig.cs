using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's RESOURCE_GROUPS service.</summary>
[PublicAPI]
public sealed record ResourceGroupsConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "RESOURCE_GROUPS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
