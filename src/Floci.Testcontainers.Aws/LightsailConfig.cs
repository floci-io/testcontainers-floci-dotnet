using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's LIGHTSAIL service.</summary>
[PublicAPI]
public sealed record LightsailConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "LIGHTSAIL";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
