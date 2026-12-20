using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's ENTRA service.</summary>
[PublicAPI]
public sealed record EntraConfig : AzServiceConfig
{
    /// <summary>Gets the default tenant id setting.</summary>
    public string DefaultTenantId { get; init; } = "00000000-0000-0000-0000-000000000002";

    /// <summary>Gets the issuer setting.</summary>
    public string? Issuer { get; init; }

    /// <summary>Gets the token lifetime seconds setting.</summary>
    public long TokenLifetimeSeconds { get; init; } = 3599;

    /// <summary>Gets the validate tokens setting.</summary>
    public bool ValidateTokens { get; init; } = false;

    /// <summary>Gets the validate client credentials setting.</summary>
    public bool ValidateClientCredentials { get; init; } = false;

    /// <summary>Gets the validate user credentials setting.</summary>
    public bool ValidateUserCredentials { get; init; } = false;

    /// <summary>Gets the signing key path setting.</summary>
    public string? SigningKeyPath { get; init; }

    /// <summary>Gets the seed file setting.</summary>
    public string? SeedFile { get; init; }

    /// <summary>Gets inline JSON to copy into the emulator before startup.</summary>
    public string? Seed { get; init; }

    internal string? ResolvedFile => SeedFile ?? (Seed is not null ? "/tmp/floci-az-entra-seed.json" : null);

    /// <inheritdoc />
    internal override IReadOnlyDictionary<string, byte[]> ResourceMappings => Seed is null
        ? new Dictionary<string, byte[]>()
        : new Dictionary<string, byte[]> { [ResolvedFile!] = Encoding.UTF8.GetBytes(Seed) };

    /// <inheritdoc />
    protected override string ServiceKey => "ENTRA";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "DEFAULT_TENANT_ID"] = DefaultTenantId;
        if (Issuer is not null)
        {
            env[prefix + "ISSUER"] = Issuer;
        }
        env[prefix + "TOKEN_LIFETIME_SECONDS"] = TokenLifetimeSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "VALIDATE_TOKENS"] = ValidateTokens ? "true" : "false";
        env[prefix + "VALIDATE_CLIENT_CREDENTIALS"] = ValidateClientCredentials ? "true" : "false";
        env[prefix + "VALIDATE_USER_CREDENTIALS"] = ValidateUserCredentials ? "true" : "false";
        if (SigningKeyPath is not null)
        {
            env[prefix + "SIGNING_KEY_PATH"] = SigningKeyPath;
        }
        if (ResolvedFile is not null)
        {
            env[prefix + "SEED_FILE"] = ResolvedFile;
        }
    }
}
