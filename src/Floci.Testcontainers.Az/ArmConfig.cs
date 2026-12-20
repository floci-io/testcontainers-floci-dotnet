using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Resource Manager (ARM) emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociAzBuilder.WithArm(ArmConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record ArmConfig : AzServiceConfig
{
    /// <summary>Gets the default subscription id setting.</summary>
    public string DefaultSubscriptionId { get; init; } = "00000000-0000-0000-0000-000000000001";

    /// <inheritdoc />
    protected override string ServiceKey => "ARM";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "DEFAULT_SUBSCRIPTION_ID"] = DefaultSubscriptionId;
    }
}
