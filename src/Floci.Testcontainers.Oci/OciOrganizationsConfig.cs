using JetBrains.Annotations;

namespace Floci.Testcontainers.Oci;

/// <summary>Configuration for Floci's Organizations service.</summary>
[PublicAPI]
public sealed record OciOrganizationsConfig : OciServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "ORGANIZATIONS";
}
