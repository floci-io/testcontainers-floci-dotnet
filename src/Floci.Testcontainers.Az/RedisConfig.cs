using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Cache for Redis emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each cache as a sibling container. It is not mocked by default, so it needs the Docker socket unless mocked.
/// Apply via <see cref="FlociAzBuilder.WithRedis(RedisConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record RedisConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the nonmock Redis defaults.</summary>
    public RedisConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the default image setting.</summary>
    public string DefaultImage
    {
        get => _defaultImage;
        init { _defaultImage = value; _defaultImageExplicit = true; }
    }

    private string _defaultImage = "valkey/valkey:8-alpine";
    private bool _defaultImageExplicit;

    /// <summary>Gets the base port setting.</summary>
    public int BasePort { get; init; } = 6379;

    /// <summary>Gets the configured range size.</summary>
    public int PortsCount { get; init; } = 10;

    /// <summary>Gets the max memory setting.</summary>
    public string MaxMemory { get; init; } = "256mb";

    /// <summary>Gets the tls enabled setting.</summary>
    public bool TlsEnabled { get; init; } = false;

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
            _defaultImageExplicit ? EnvPrefix + "DEFAULT_IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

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
        env[prefix + "MAX_PORT"] = PortRange.Maximum(BasePort, PortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
