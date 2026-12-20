using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's EFS service.</summary>
[PublicAPI]
public sealed record EfsConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "EFS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
