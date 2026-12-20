using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CODEPIPELINE service.</summary>
[PublicAPI]
public sealed record CodePipelineConfig : FlociServiceConfig
{
    /// <summary>Gets the source poll interval ms setting.</summary>
    public long SourcePollIntervalMs { get; init; } = 500;

    /// <summary>Gets the worker poll interval ms setting.</summary>
    public long WorkerPollIntervalMs { get; init; } = 100;

    /// <inheritdoc />
    protected override string ServiceKey => "CODEPIPELINE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "SOURCE_POLL_INTERVAL_MS"] = SourcePollIntervalMs.ToString(CultureInfo.InvariantCulture);
        env[prefix + "WORKER_POLL_INTERVAL_MS"] = WorkerPollIntervalMs.ToString(CultureInfo.InvariantCulture);
    }
}
