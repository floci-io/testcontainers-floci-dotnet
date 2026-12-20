using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's ACCOUNT service.</summary>
[PublicAPI]
public sealed record AccountConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "ACCOUNT";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
