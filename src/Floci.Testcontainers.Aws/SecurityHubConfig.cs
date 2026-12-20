using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SECURITYHUB service.</summary>
[PublicAPI]
public sealed record SecurityHubConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "SECURITYHUB";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
