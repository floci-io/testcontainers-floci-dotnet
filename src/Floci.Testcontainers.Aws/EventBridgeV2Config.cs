using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's EVENTBRIDGEV2 service.</summary>
[PublicAPI]
public sealed record EventBridgeV2Config : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "EVENTBRIDGEV2";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
