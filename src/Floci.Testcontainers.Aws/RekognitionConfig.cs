using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's REKOGNITION service.</summary>
[PublicAPI]
public sealed record RekognitionConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "REKOGNITION";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
