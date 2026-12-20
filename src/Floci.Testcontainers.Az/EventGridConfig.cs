using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Event Grid emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociAzBuilder.WithEventGrid(EventGridConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record EventGridConfig : AzServiceConfig
{
    /// <summary>Gets the default region setting.</summary>
    public string? DefaultRegion { get; init; }

    /// <summary>Gets the max delivery attempts setting.</summary>
    public int MaxDeliveryAttempts { get; init; } = 30;

    /// <inheritdoc />
    protected override string ServiceKey => "EVENT_GRID";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (DefaultRegion is not null)
        {
            env[prefix + "DEFAULT_REGION"] = DefaultRegion;
        }
        env[prefix + "MAX_DELIVERY_ATTEMPTS"] = MaxDeliveryAttempts.ToString(CultureInfo.InvariantCulture);
    }
}
