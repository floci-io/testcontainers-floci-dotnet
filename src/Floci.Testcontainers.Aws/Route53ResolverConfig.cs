using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's ROUTE53RESOLVER service.</summary>
[PublicAPI]
public sealed record Route53ResolverConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "ROUTE53RESOLVER";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
