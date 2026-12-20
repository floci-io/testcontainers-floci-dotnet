using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>Configuration for Floci's CloudBilling service.</summary>
[PublicAPI]
public sealed record CloudBillingConfig : GcpServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "CLOUDBILLING";
}
