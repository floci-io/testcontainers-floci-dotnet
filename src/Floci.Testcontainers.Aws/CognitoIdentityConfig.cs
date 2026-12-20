using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's COGNITOIDENTITY service.</summary>
[PublicAPI]
public sealed record CognitoIdentityConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "COGNITOIDENTITY";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
