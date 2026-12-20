using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CONTROLTOWER service.</summary>
[PublicAPI]
public sealed record ControlTowerConfig : FlociServiceConfig
{
    /// <summary>Gets the seed landing zone setting.</summary>
    public bool SeedLandingZone { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "CONTROLTOWER";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "SEED_LANDING_ZONE"] = SeedLandingZone ? "true" : "false";
    }
}
