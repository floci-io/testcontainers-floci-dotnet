using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's RDS emulation.
/// </summary>
/// <remarks>
/// RDS is a container-based service: Floci spawns a real database container (PostgreSQL, MySQL,
/// or MariaDB) per instance and fronts it with a proxy on a published port. This requires the
/// Docker socket (mounted automatically) and the proxy port range published 1:1 to the host.
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithRds(new RdsConfig { PostgresImage = "postgres:16-alpine" })
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record RdsConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets the base port of the RDS proxy port range. Defaults to <c>7000</c>.
    /// </summary>
    public int ProxyBasePort { get; init; } = 7000;

    /// <summary>
    /// Gets the number of ports allocated to the RDS proxy, starting at <see cref="ProxyBasePort" />.
    /// Defaults to <c>10</c>.
    /// </summary>
    public int ProxyPortsCount { get; init; } = 10;

    /// <summary>
    /// Gets the default Docker image for PostgreSQL instances. Defaults to <c>postgres:16-alpine</c>.
    /// </summary>
    public string PostgresImage { get; init; } = "postgres:16-alpine";

    /// <summary>
    /// Gets the default Docker image for MySQL instances. Defaults to <c>mysql:8.0</c>.
    /// </summary>
    public string MysqlImage { get; init; } = "mysql:8.0";

    /// <summary>
    /// Gets the default Docker image for MariaDB instances. Defaults to <c>mariadb:11</c>.
    /// </summary>
    public string MariadbImage { get; init; } = "mariadb:11";

    /// <summary>
    /// Gets the Docker network that spawned database containers join, or <see langword="null" />
    /// to use the default bridge network.
    /// </summary>
    public string? DockerNetwork { get; init; }

    /// <summary>
    /// Gets the hostname Floci advertises in RDS endpoints, or <see langword="null" /> to advertise
    /// the Docker host that publishes the proxy ports, so clients on the host can connect. Mirrors
    /// the Java module's <c>endpointHost</c>; the builder fills in the Docker host when this is unset.
    /// </summary>
    public string? EndpointHost { get; init; }

    /// <summary>
    /// Gets the highest port in the RDS proxy port range.
    /// </summary>
    public int ProxyMaxPort => PortRange.Maximum(ProxyBasePort, ProxyPortsCount);

    /// <summary>Gets mock; defaults to <c>false</c>.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets default sql server image; null preserves the emulator default.</summary>
    public string? DefaultSqlServerImage { get; init; }

    /// <summary>Gets iam token endpoint binding; null preserves the emulator default.</summary>
    public bool? IamTokenEndpointBinding { get; init; }

    /// <summary>Gets proxy handshake timeout millis; null preserves the emulator default.</summary>
    public int? ProxyHandshakeTimeoutMillis { get; init; }

    /// <summary>Gets proxy backend connect timeout millis; null preserves the emulator default.</summary>
    public int? ProxyBackendConnectTimeoutMillis { get; init; }

    /// <summary>Gets proxy max connections; null preserves the emulator default.</summary>
    public int? ProxyMaxConnections { get; init; }

    /// <summary>Gets aurora auto pause enabled; null preserves the emulator default.</summary>
    public bool? AuroraAutoPauseEnabled { get; init; }

    /// <summary>Gets aurora resume delay millis; null preserves the emulator default.</summary>
    public int? AuroraResumeDelayMillis { get; init; }

    /// <summary>Gets export staging bucket; null preserves the emulator default.</summary>
    public string? ExportStagingBucket { get; init; }

    /// <summary>
    /// Gets a value indicating whether <c>Describe*</c> reports the port a client requested
    /// instead of the proxy port. Defaults to <see langword="false" />.
    /// </summary>
    /// <remarks>
    /// This changes only what <c>Describe*</c> reports; the proxy still listens on its own port, so
    /// keep it off when using the described endpoint as a connection string.
    /// </remarks>
    public bool AdvertiseRequestedPort { get; init; } = false;

    /// <summary>
    /// Gets a value indicating whether DB instances, clusters and proxies in a Docker-backed VPC
    /// are served at their own addresses there. Defaults to <see langword="false" />.
    /// </summary>
    public bool EndpointsInVpc { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "RDS";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    internal override IReadOnlyCollection<int> FixedHostPorts =>
        PortRange.Ports(ProxyBasePort, ProxyPortsCount);

    internal override IReadOnlyCollection<int> EffectiveFixedHostPorts(IReadOnlyDictionary<string, string> environment)
    {
        if (Flag(environment, "MOCK", Enabled && Mock)) { return Array.Empty<int>(); }
        var first = ReadPort(environment, "PROXY_BASE_PORT", Enabled ? ProxyBasePort : 7001);
        var last = environment.ContainsKey(EnvPrefix + "PROXY_MAX_PORT")
            ? ReadPort(environment, "PROXY_MAX_PORT", 1) : Enabled ? PortRange.Maximum(first, ProxyPortsCount) : 7099;
        return PortRange.Ports(first, last - first + 1);
    }

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = (Mock ? "true" : "false");
        if (DefaultSqlServerImage is not null) { env[prefix + "DEFAULT_SQL_SERVER_IMAGE"] = DefaultSqlServerImage; }
        if (IamTokenEndpointBinding is not null) { env[prefix + "IAM_TOKEN_ENDPOINT_BINDING"] = (IamTokenEndpointBinding.Value ? "true" : "false"); }
        if (ProxyHandshakeTimeoutMillis is not null) { env[prefix + "PROXY_HANDSHAKE_TIMEOUT_MILLIS"] = ProxyHandshakeTimeoutMillis.Value.ToString(CultureInfo.InvariantCulture); }
        if (ProxyBackendConnectTimeoutMillis is not null) { env[prefix + "PROXY_BACKEND_CONNECT_TIMEOUT_MILLIS"] = ProxyBackendConnectTimeoutMillis.Value.ToString(CultureInfo.InvariantCulture); }
        if (ProxyMaxConnections is not null) { env[prefix + "PROXY_MAX_CONNECTIONS"] = ProxyMaxConnections.Value.ToString(CultureInfo.InvariantCulture); }
        if (AuroraAutoPauseEnabled is not null) { env[prefix + "AURORA_AUTO_PAUSE_ENABLED"] = (AuroraAutoPauseEnabled.Value ? "true" : "false"); }
        if (AuroraResumeDelayMillis is not null) { env[prefix + "AURORA_RESUME_DELAY_MILLIS"] = AuroraResumeDelayMillis.Value.ToString(CultureInfo.InvariantCulture); }
        if (ExportStagingBucket is not null) { env[prefix + "EXPORT_STAGING_BUCKET"] = ExportStagingBucket; }
        env[prefix + "PROXY_BASE_PORT"] = ProxyBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "PROXY_MAX_PORT"] = ProxyMaxPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DEFAULT_POSTGRES_IMAGE"] = PostgresImage;
        env[prefix + "DEFAULT_MYSQL_IMAGE"] = MysqlImage;
        env[prefix + "DEFAULT_MARIADB_IMAGE"] = MariadbImage;
        env[prefix + "ADVERTISE_REQUESTED_PORT"] = AdvertiseRequestedPort ? "true" : "false";
        env[prefix + "ENDPOINTS_IN_VPC"] = EndpointsInVpc ? "true" : "false";

        if (!string.IsNullOrEmpty(DockerNetwork))
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork!;
        }

        if (!string.IsNullOrEmpty(EndpointHost))
        {
            env[prefix + "ENDPOINT_HOST"] = EndpointHost!;
        }
    }
}
