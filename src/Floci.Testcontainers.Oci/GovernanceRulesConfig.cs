using JetBrains.Annotations;

namespace Floci.Testcontainers.Oci;

/// <summary>Configuration for Floci's GovernanceRules service.</summary>
[PublicAPI]
public sealed record GovernanceRulesConfig : OciServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "GOVERNANCERULES";
}
