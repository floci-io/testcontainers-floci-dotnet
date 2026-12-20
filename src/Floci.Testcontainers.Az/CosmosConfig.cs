using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Cosmos DB emulation.
/// </summary>
/// <remarks>
/// The MongoDB, PostgreSQL, Cassandra and Gremlin APIs run their engine in a sibling container, so
/// Cosmos DB needs the Docker socket while one of them is enabled, unless it is mocked or
/// <see cref="EngineStartup" /> is <c>disabled</c>. All four are disabled by default.
/// <code>
/// await using var floci = new FlociAzBuilder("floci/floci-az:latest")
///     .WithCosmos(new CosmosConfig { MongoDb = true })
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record CosmosConfig : AzMockableServiceConfig
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CosmosConfig" /> class.
    /// </summary>
    public CosmosConfig()
        : base(mockedByDefault: false)
    {
    }

    /// <summary>
    /// Gets when engine containers start: <c>on-demand</c> (the default) or <c>disabled</c>.
    /// </summary>
    public string EngineStartup { get; init; } = "on-demand";

    /// <summary>
    /// Gets a value indicating whether the MongoDB API engine is enabled. Defaults to <see langword="false" />.
    /// </summary>
    public bool MongoDb { get; init; }

    /// <summary>
    /// Gets a value indicating whether the PostgreSQL API engine is enabled. Defaults to <see langword="false" />.
    /// </summary>
    public bool PostgreSql { get; init; }

    /// <summary>
    /// Gets a value indicating whether the Cassandra API engine is enabled. Defaults to <see langword="false" />.
    /// </summary>
    public bool Cassandra { get; init; }

    /// <summary>
    /// Gets a value indicating whether the Gremlin API engine is enabled. Defaults to <see langword="false" />.
    /// </summary>
    public bool Gremlin { get; init; }

    /// <summary>Gets the default Cosmos API.</summary>
    public string DefaultApi { get; init; } = "nosql";

    /// <summary>Gets detailed settings for the NoSql API, overriding its legacy enable switch when present.</summary>
    public CosmosApiConfig? NoSqlSettings { get; init; }

    /// <summary>Gets detailed settings for the MongoDb API, overriding its legacy enable switch when present.</summary>
    public CosmosApiConfig? MongoDbSettings { get; init; }

    /// <summary>Gets detailed settings for the PostgreSql API, overriding its legacy enable switch when present.</summary>
    public CosmosApiConfig? PostgreSqlSettings { get; init; }

    /// <summary>Gets detailed settings for the Cassandra API, overriding its legacy enable switch when present.</summary>
    public CosmosApiConfig? CassandraSettings { get; init; }

    /// <summary>Gets detailed settings for the Gremlin API, overriding its legacy enable switch when present.</summary>
    public CosmosApiConfig? GremlinSettings { get; init; }

    /// <summary>Gets detailed settings for the Table API, overriding its legacy enable switch when present.</summary>
    public CosmosApiConfig? TableSettings { get; init; }

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
        NoSqlSettings?.Image is not null ? EnvPrefix + "ENGINES_NOSQL_IMAGE" : null,
        MongoDbSettings?.Image is not null ? EnvPrefix + "ENGINES_MONGODB_IMAGE" : null,
        PostgreSqlSettings?.Image is not null ? EnvPrefix + "ENGINES_POSTGRESQL_IMAGE" : null,
        CassandraSettings?.Image is not null ? EnvPrefix + "ENGINES_CASSANDRA_IMAGE" : null,
        GremlinSettings?.Image is not null ? EnvPrefix + "ENGINES_GREMLIN_IMAGE" : null,
        TableSettings?.Image is not null ? EnvPrefix + "ENGINES_TABLE_IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

    /// <inheritdoc />
    protected override string ServiceKey => "COSMOS";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess =>
        !Mocked
        && !string.Equals(EngineStartup, "disabled", StringComparison.OrdinalIgnoreCase)
        && ((MongoDbSettings?.Enabled ?? MongoDb) || (PostgreSqlSettings?.Enabled ?? PostgreSql) || (CassandraSettings?.Enabled ?? Cassandra) || (GremlinSettings?.Enabled ?? Gremlin));

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "ENGINES_STARTUP"] = EngineStartup;
        env[prefix + "ENGINES_DEFAULT_API"] = DefaultApi;
        env[prefix + "ENGINES_MONGODB_ENABLED"] = (MongoDbSettings?.Enabled ?? MongoDb) ? "true" : "false";
        env[prefix + "ENGINES_POSTGRESQL_ENABLED"] = (PostgreSqlSettings?.Enabled ?? PostgreSql) ? "true" : "false";
        env[prefix + "ENGINES_CASSANDRA_ENABLED"] = (CassandraSettings?.Enabled ?? Cassandra) ? "true" : "false";
        env[prefix + "ENGINES_GREMLIN_ENABLED"] = (GremlinSettings?.Enabled ?? Gremlin) ? "true" : "false";
        void Api(string name, CosmosApiConfig? settings)
        {
            if (settings is null) { return; }
            env[prefix + "ENGINES_" + name + "_ENABLED"] = settings.Enabled ? "true" : "false";
            if (settings.Image is not null) { env[prefix + "ENGINES_" + name + "_IMAGE"] = settings.Image; }
            if (settings.Port is { } port) { env[prefix + "ENGINES_" + name + "_PORT"] = port.ToString(CultureInfo.InvariantCulture); }
        }
        Api("NOSQL", NoSqlSettings ?? new CosmosApiConfig());
        Api("MONGODB", MongoDbSettings);
        Api("POSTGRESQL", PostgreSqlSettings);
        Api("CASSANDRA", CassandraSettings);
        Api("GREMLIN", GremlinSettings);
        Api("TABLE", TableSettings ?? new CosmosApiConfig());
    }
}
