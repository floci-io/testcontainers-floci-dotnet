using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's NETWORKFIREWALL service.</summary>
[PublicAPI]
public sealed record NetworkFirewallConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "NETWORKFIREWALL";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
