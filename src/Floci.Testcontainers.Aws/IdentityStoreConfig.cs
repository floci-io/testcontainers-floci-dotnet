using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's IDENTITYSTORE service.</summary>
[PublicAPI]
public sealed record IdentityStoreConfig : FlociServiceConfig
{
    /// <summary>Gets the scim bearer token setting.</summary>
    public string ScimBearerToken { get; init; } = "floci-scim-token";

    /// <inheritdoc />
    protected override string ServiceKey => "IDENTITYSTORE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "SCIM_BEARER_TOKEN"] = ScimBearerToken;
    }
}
