using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's QUICKSIGHT service.</summary>
[PublicAPI]
public sealed record QuickSightConfig : FlociServiceConfig
{
    /// <summary>Gets the embed base url setting.</summary>
    public string? EmbedBaseUrl { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "QUICKSIGHT";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (EmbedBaseUrl is not null)
        {
            env[prefix + "EMBED_BASE_URL"] = EmbedBaseUrl;
        }
    }
}
