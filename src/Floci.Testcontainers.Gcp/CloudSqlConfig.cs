using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Cloud SQL emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each instance as a PostgreSQL or MySQL sibling container, so it needs the Docker socket unless <see cref="GcpMockableServiceConfig.Mock" /> is set.
/// Apply via <see cref="FlociGcpBuilder.WithCloudSql(CloudSqlConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record CloudSqlConfig : GcpMockableServiceConfig
{
    /// <summary>Gets the postgres15 image setting.</summary>
    public string Postgres15Image { get; init; } = "postgres:15.18-alpine";

    /// <summary>Gets the postgres16 image setting.</summary>
    public string Postgres16Image { get; init; } = "postgres:16.14-alpine";

    /// <summary>Gets the postgres17 image setting.</summary>
    public string Postgres17Image { get; init; } = "postgres:17.10-alpine";

    /// <summary>Gets the postgres18 image setting.</summary>
    public string Postgres18Image { get; init; } = "postgres:18.4-alpine";

    /// <summary>Gets the mysql80 image setting.</summary>
    public string Mysql80Image { get; init; } = "mysql:8.0.46";

    /// <summary>Gets the mysql84 image setting.</summary>
    public string Mysql84Image { get; init; } = "mysql:8.4.11";

    /// <summary>Gets the startup timeout seconds setting.</summary>
    public int StartupTimeoutSeconds { get; init; } = 90;

    /// <inheritdoc />
    protected override string ServiceKey => "CLOUDSQL";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "POSTGRES15_IMAGE"] = Postgres15Image;
        env[prefix + "POSTGRES16_IMAGE"] = Postgres16Image;
        env[prefix + "POSTGRES17_IMAGE"] = Postgres17Image;
        env[prefix + "POSTGRES18_IMAGE"] = Postgres18Image;
        env[prefix + "MYSQL80_IMAGE"] = Mysql80Image;
        env[prefix + "MYSQL84_IMAGE"] = Mysql84Image;
        env[prefix + "STARTUP_TIMEOUT_SECONDS"] = StartupTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
