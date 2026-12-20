using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's ManagementGroups service.</summary>
[PublicAPI]
public sealed record ManagementGroupsConfig : AzServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "MANAGEMENT_GROUPS";
}
