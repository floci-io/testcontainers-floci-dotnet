using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's IAM emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociGcpBuilder.WithIam(GcpIamConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record GcpIamConfig : GcpServiceConfig
{
    /// <summary>Gets the authorization mode setting.</summary>
    public GcpAuthorizationMode AuthorizationMode { get; init; } = GcpAuthorizationMode.Disabled;

    /// <summary>Gets the bootstrap admin member setting.</summary>
    public string? BootstrapAdminMember { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "IAM";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "AUTHORIZATION_MODE"] = AuthorizationMode.ToString().ToLowerInvariant();
        if (BootstrapAdminMember is not null)
        {
            env[prefix + "BOOTSTRAP_ADMIN_MEMBER"] = BootstrapAdminMember;
        }
    }
}
