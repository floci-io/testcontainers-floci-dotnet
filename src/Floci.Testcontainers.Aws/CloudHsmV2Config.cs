using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CLOUDHSMV2 service.</summary>
[PublicAPI]
public sealed record CloudHsmV2Config : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "CLOUDHSMV2";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
