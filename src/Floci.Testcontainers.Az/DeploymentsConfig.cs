using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's Deployments service.</summary>
[PublicAPI]
public sealed record DeploymentsConfig : AzServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "DEPLOYMENTS";
}
