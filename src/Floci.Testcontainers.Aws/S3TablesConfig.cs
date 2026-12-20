using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's S3TABLES service.</summary>
[PublicAPI]
public sealed record S3TablesConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "S3TABLES";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
