using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's REDIS service.</summary>
[PublicAPI]
public sealed record RedisConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the nonmock Redis defaults.</summary>
    public RedisConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage { get; init; } = "valkey/valkey:8-alpine";

    /// <summary>Gets the base port setting.</summary>
    public int BasePort { get; init; } = 6379;

    /// <summary>Gets the configured range size.</summary>
    public int PortsCount { get; init; } = 10;

    /// <summary>Gets the max memory setting.</summary>
    public string MaxMemory { get; init; } = "256mb";

    /// <summary>Gets the tls enabled setting.</summary>
    public bool TlsEnabled { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "REDIS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "DEFAULT_IMAGE"] = DefaultImage;
        env[prefix + "BASE_PORT"] = BasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "MAX_MEMORY"] = MaxMemory;
        env[prefix + "TLS_ENABLED"] = TlsEnabled ? "true" : "false";
        env[prefix + "MAX_PORT"] = (BasePort + PortsCount - 1).ToString(CultureInfo.InvariantCulture);
    }
}
