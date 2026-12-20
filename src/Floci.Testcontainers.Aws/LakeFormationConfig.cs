using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's LAKEFORMATION service.</summary>
[PublicAPI]
public sealed record LakeFormationConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "LAKEFORMATION";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
