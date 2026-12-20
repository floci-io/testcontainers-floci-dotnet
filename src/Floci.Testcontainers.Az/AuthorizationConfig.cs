using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's Authorization service.</summary>
[PublicAPI]
public sealed record AuthorizationConfig : AzServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "AUTHORIZATION";
}
