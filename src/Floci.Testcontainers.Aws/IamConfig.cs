using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's IAM emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithIam(IamConfig)" />:
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithIam(new IamConfig { EnforcementEnabled = true })
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record IamConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets a value indicating whether IAM enforcement is enabled. Defaults to <see langword="false" />.
    /// </summary>
    public bool EnforcementEnabled { get; init; } = false;

    /// <summary>
    /// Gets the access key id of the seeded deployer principal: <c>floci</c>, or 16 to 128 word
    /// characters to be able to deactivate or delete the key. Defaults to <c>"floci"</c>.
    /// </summary>
    public string SeedDeployerAccessKeyId { get; init; } = "floci";

    /// <summary>
    /// Gets the path, inside the container, of the file holding the permissions boundaries AWS
    /// registers for a delegation partner out of band, or <see langword="null" /> (the default) to
    /// keep Floci's default.
    /// </summary>
    public string? PartnerPermissionBoundariesPath { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "IAM";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "ENFORCEMENT_ENABLED"] = EnforcementEnabled ? "true" : "false";
        env[prefix + "SEED_DEPLOYER_ACCESS_KEY_ID"] = SeedDeployerAccessKeyId;
        if (PartnerPermissionBoundariesPath is not null)
        {
            env[prefix + "PARTNER_PERMISSION_BOUNDARIES_PATH"] = PartnerPermissionBoundariesPath;
        }
    }
}
