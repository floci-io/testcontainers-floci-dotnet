using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's BCM_PRICING_CALCULATOR service.</summary>
[PublicAPI]
public sealed record BcmPricingCalculatorConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "BCM_PRICING_CALCULATOR";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
