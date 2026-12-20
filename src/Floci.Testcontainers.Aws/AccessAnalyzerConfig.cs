using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's ACCESSANALYZER service.</summary>
[PublicAPI]
public sealed record AccessAnalyzerConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "ACCESSANALYZER";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
