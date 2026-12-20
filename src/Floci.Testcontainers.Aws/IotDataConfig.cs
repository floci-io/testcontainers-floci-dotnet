using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's IOTDATA service.</summary>
[PublicAPI]
public sealed record IotDataConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "IOTDATA";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
