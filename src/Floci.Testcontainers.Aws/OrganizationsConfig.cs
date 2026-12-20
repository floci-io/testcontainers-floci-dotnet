using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's ORGANIZATIONS service.</summary>
[PublicAPI]
public sealed record OrganizationsConfig : FlociServiceConfig
{
    /// <summary>Gets the scp enforcement enabled setting.</summary>
    public bool ScpEnforcementEnabled { get; init; } = false;

    /// <summary>Gets the management account email setting.</summary>
    public string? ManagementAccountEmail { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "ORGANIZATIONS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "SCP_ENFORCEMENT_ENABLED"] = ScpEnforcementEnabled ? "true" : "false";
        if (ManagementAccountEmail is not null)
        {
            env[prefix + "MANAGEMENT_ACCOUNT_EMAIL"] = ManagementAccountEmail;
        }
    }
}
