using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's BEDROCK service.</summary>
[PublicAPI]
public sealed record BedrockConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "BEDROCK";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
