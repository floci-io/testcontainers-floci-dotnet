using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's TRANSLATE service.</summary>
[PublicAPI]
public sealed record TranslateConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "TRANSLATE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
