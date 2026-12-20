using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's PAYMENTCRYPTOGRAPHY service.</summary>
[PublicAPI]
public sealed record PaymentCryptographyConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "PAYMENTCRYPTOGRAPHY";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
