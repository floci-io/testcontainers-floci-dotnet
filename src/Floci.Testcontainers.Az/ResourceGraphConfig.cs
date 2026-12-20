using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's ResourceGraph service.</summary>
[PublicAPI]
public sealed record ResourceGraphConfig : AzServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "RESOURCE_GRAPH";
}
