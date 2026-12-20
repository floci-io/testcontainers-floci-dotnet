using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's FIS service.</summary>
[PublicAPI]
public sealed record FisConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "FIS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
