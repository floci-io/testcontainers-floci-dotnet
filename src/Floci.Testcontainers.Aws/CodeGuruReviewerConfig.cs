using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CODEGURUREVIEWER service.</summary>
[PublicAPI]
public sealed record CodeGuruReviewerConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "CODEGURUREVIEWER";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
