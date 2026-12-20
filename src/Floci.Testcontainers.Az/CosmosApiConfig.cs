using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration of one Cosmos DB API engine.</summary>
[PublicAPI]
public sealed record CosmosApiConfig
{
    /// <summary>Gets whether the API engine is enabled.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets an optional image override for the engine.</summary>
    public string? Image { get; init; }

    /// <summary>Gets an optional host port for the engine.</summary>
    public int? Port { get; init; }
}
