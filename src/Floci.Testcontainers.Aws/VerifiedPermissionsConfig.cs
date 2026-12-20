using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's VERIFIEDPERMISSIONS service.</summary>
[PublicAPI]
public sealed record VerifiedPermissionsConfig : FlociServiceConfig
{
    /// <summary>Gets the cedar url setting.</summary>
    public string? CedarUrl { get; init; }

    /// <summary>Gets the cedar image setting.</summary>
    public string CedarImage { get; init; } = "floci/floci-sidecar-cedar:1.1.0";

    /// <inheritdoc />
    protected override string ServiceKey => "VERIFIEDPERMISSIONS";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => String.IsNullOrEmpty(CedarUrl);

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (CedarUrl is not null)
        {
            env[prefix + "CEDAR_URL"] = CedarUrl;
        }
        env[prefix + "CEDAR_IMAGE"] = CedarImage;
    }
}
