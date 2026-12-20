using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's GUARDDUTY service.</summary>
[PublicAPI]
public sealed record GuardDutyConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "GUARDDUTY";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
