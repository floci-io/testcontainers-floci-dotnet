using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's XRAY service.</summary>
[PublicAPI]
public sealed record XrayConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "XRAY";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
