using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Managed Identity emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociAzBuilder.WithManagedIdentity(ManagedIdentityConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record ManagedIdentityConfig : AzServiceConfig
{
    /// <summary>Gets the system assigned scope setting.</summary>
    public string? SystemAssignedScope { get; init; }

    /// <summary>Gets the app service enabled setting.</summary>
    public bool AppServiceEnabled { get; init; } = true;

    /// <summary>Gets the app service path setting.</summary>
    public string AppServicePath { get; init; } = "msi/token";

    /// <summary>Gets the app service header secret setting.</summary>
    public string AppServiceHeaderSecret { get; init; } = "floci-az-msi-secret";

    /// <inheritdoc />
    protected override string ServiceKey => "MANAGED_IDENTITY";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (SystemAssignedScope is not null)
        {
            env[prefix + "SYSTEM_ASSIGNED_SCOPE"] = SystemAssignedScope;
        }
        env[prefix + "APP_SERVICE_ENABLED"] = AppServiceEnabled ? "true" : "false";
        env[prefix + "APP_SERVICE_PATH"] = AppServicePath;
        env[prefix + "APP_SERVICE_HEADER_SECRET"] = AppServiceHeaderSecret;
    }
}
