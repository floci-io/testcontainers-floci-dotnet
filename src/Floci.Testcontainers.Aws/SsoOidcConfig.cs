using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SSOOIDC service.</summary>
[PublicAPI]
public sealed record SsoOidcConfig : FlociServiceConfig
{
    /// <summary>Gets the local principal id setting.</summary>
    public string? LocalPrincipalId { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "SSOOIDC";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (LocalPrincipalId is not null)
        {
            env[prefix + "LOCAL_PRINCIPAL_ID"] = LocalPrincipalId;
        }
    }
}
