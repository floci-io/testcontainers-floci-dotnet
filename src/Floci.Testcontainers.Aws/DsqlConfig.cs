using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's DSQL service.</summary>
[PublicAPI]
public sealed record DsqlConfig : FlociServiceConfig
{
    /// <summary>Gets the mock setting.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets the port setting.</summary>
    public int Port { get; init; } = 5432;

    /// <summary>Gets the endpoint suffix setting.</summary>
    public string EndpointSuffix { get; init; } = "localhost.floci.io";

    /// <summary>Gets the image setting.</summary>
    public string Image { get; init; } = "postgres:16-alpine";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <summary>
    /// Gets where cluster databases live: <see cref="DsqlBackend.Docker" /> (a PostgreSQL
    /// container per cluster, the default) or <see cref="DsqlBackend.External" /> (a PostgreSQL
    /// server that already runs).
    /// </summary>
    public DsqlBackend Backend { get; init; } = DsqlBackend.Docker;

    /// <summary>
    /// Gets the host of the PostgreSQL server of the external backend, or <see langword="null" />
    /// (the default) to keep Floci's default.
    /// </summary>
    public string? ExternalHost { get; init; }

    /// <summary>Gets the port of the PostgreSQL server of the external backend. Defaults to <c>5432</c>.</summary>
    public int ExternalPort { get; init; } = 5432;

    /// <summary>Gets the database Floci uses on the external PostgreSQL server. Defaults to <c>"postgres"</c>.</summary>
    public string ExternalDatabase { get; init; } = "postgres";

    /// <summary>Gets the role Floci connects to the external PostgreSQL server as. Defaults to <c>"postgres"</c>.</summary>
    public string ExternalUsername { get; init; } = "postgres";

    /// <summary>
    /// Gets the password of the role Floci connects to the external PostgreSQL server as, or
    /// <see langword="null" /> (the default) to keep Floci's default.
    /// </summary>
    public string? ExternalPassword { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "DSQL";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock && Backend == DsqlBackend.Docker;

    /// <inheritdoc />
    // DsqlEndpoint binds this listener inside the emulator and routes each connection to
    // its cluster's PostgreSQL sibling. The database backend port itself is not exposed here.
    internal override IReadOnlyCollection<int> RandomHostPorts(IReadOnlyDictionary<string, string> environment)
    {
        var mock = environment.TryGetValue("FLOCI_SERVICES_DSQL_MOCK", out var m) ? String.Equals(m, "true", StringComparison.OrdinalIgnoreCase) : Mock;
        var enabled = !environment.TryGetValue("FLOCI_SERVICES_DSQL_ENABLED", out var e) || !String.Equals(e, "false", StringComparison.OrdinalIgnoreCase);
        var port = environment.TryGetValue("FLOCI_SERVICES_DSQL_PORT", out var p) && Int32.TryParse(p, out var number) ? number : Port;
        return enabled && !mock ? new[] { port } : Array.Empty<int>();
    }

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "PORT"] = Port.ToString(CultureInfo.InvariantCulture);
        env[prefix + "ENDPOINT_SUFFIX"] = EndpointSuffix;
        env[prefix + "IMAGE"] = Image;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "BACKEND"] = Backend == DsqlBackend.External ? "external" : "docker";
        if (ExternalHost is not null)
        {
            env[prefix + "EXTERNAL_HOST"] = ExternalHost;
        }
        env[prefix + "EXTERNAL_PORT"] = ExternalPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "EXTERNAL_DATABASE"] = ExternalDatabase;
        env[prefix + "EXTERNAL_USERNAME"] = ExternalUsername;
        if (ExternalPassword is not null)
        {
            env[prefix + "EXTERNAL_PASSWORD"] = ExternalPassword;
        }
    }
}

/// <summary>Where Floci's DSQL emulation keeps cluster databases.</summary>
public enum DsqlBackend
{
    /// <summary>A PostgreSQL container per cluster, which needs the Docker socket.</summary>
    Docker,
    /// <summary>A PostgreSQL server that already runs, named by the <c>External*</c> settings.</summary>
    External
}
