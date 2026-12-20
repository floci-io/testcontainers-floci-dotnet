using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's COMPREHEND service.</summary>
[PublicAPI]
public sealed record ComprehendConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "COMPREHEND";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
