using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's RUM service.</summary>
[PublicAPI]
public sealed record RumConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "RUM";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
