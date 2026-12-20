using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's RESOURCEEXPLORER2 service.</summary>
[PublicAPI]
public sealed record ResourceExplorer2Config : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "RESOURCEEXPLORER2";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
