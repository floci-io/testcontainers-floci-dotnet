using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Policy emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociAzBuilder.WithPolicy(PolicyConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record PolicyConfig : AzServiceConfig
{
    /// <summary>Gets the enforcement setting.</summary>
    public bool Enforcement { get; init; } = true;

    /// <summary>Gets the insights setting.</summary>
    public bool Insights { get; init; } = true;

    /// <inheritdoc />
    protected override string ServiceKey => "POLICY";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "ENFORCEMENT"] = Enforcement ? "true" : "false";
        env[prefix + "INSIGHTS"] = Insights ? "true" : "false";
    }
}
