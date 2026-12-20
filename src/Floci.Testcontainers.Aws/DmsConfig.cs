using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's DMS service.</summary>
[PublicAPI]
public sealed record DmsConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "DMS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
