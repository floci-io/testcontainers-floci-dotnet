using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's KINESIS_ANALYTICS service.</summary>
[PublicAPI]
public sealed record KinesisAnalyticsConfig : FlociServiceConfig
{
    /// <summary>Gets the mock setting.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets the default image setting.</summary>
    public string? DefaultImage { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "KINESIS_ANALYTICS";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        if (DefaultImage is not null)
        {
            env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        }
    }
}
