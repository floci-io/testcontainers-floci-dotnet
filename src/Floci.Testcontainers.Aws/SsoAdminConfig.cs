using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SSOADMIN service.</summary>
[PublicAPI]
public sealed record SsoAdminConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "SSOADMIN";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
