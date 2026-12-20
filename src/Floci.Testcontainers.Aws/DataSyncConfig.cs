using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's DATASYNC service.</summary>
[PublicAPI]
public sealed record DataSyncConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "DATASYNC";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
