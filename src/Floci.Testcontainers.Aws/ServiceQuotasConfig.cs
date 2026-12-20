using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SERVICEQUOTAS service.</summary>
[PublicAPI]
public sealed record ServiceQuotasConfig : FlociServiceConfig
{
    /// <summary>Gets the standard on demand vcpus setting.</summary>
    public int StandardOnDemandVcpus { get; init; } = 5;

    /// <inheritdoc />
    protected override string ServiceKey => "SERVICEQUOTAS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "STANDARD_ON_DEMAND_VCPUS"] = StandardOnDemandVcpus.ToString(CultureInfo.InvariantCulture);
    }
}
