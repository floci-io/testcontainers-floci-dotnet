using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CONNECT service.</summary>
[PublicAPI]
public sealed record ConnectConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "CONNECT";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
