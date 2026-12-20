using System;
using System.Collections.Generic;
using System.Linq;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Images;

namespace Floci.Testcontainers.Az;

internal sealed class SidecarImageSubstitution
{
    private const string Prefix = "FLOCI_AZ_SERVICES_";
    private const string CredentialsPrefix = "FLOCI_AZ_DOCKER_REGISTRY_CREDENTIALS_";
    private static readonly IReadOnlyDictionary<string, string> TypedDefaults = new FlociServiceConfig[]
    {
        new AcrConfig(), new AksConfig(), new EventHubConfig(), new MariaDbConfig(), new MySqlConfig(),
        new PostgresConfig(), new RedisConfig(), new ServiceBusConfig(), new SqlConfig(), new VmConfig(),
    }.SelectMany(config => config.BuildEnvironment()).ToDictionary(pair => pair.Key, pair => pair.Value);

    private readonly IReadOnlyDictionary<string, string>? _images;
    private readonly Func<string, SidecarRegistryCredentials?> _credentials;

    internal SidecarImageSubstitution(IReadOnlyDictionary<string, string>? images, Func<string, SidecarRegistryCredentials?>? credentials)
    {
        _images = images is null ? null : images.ToDictionary(pair => pair.Key, pair => pair.Value);
        _credentials = credentials ?? DockerSidecarCredentials.Resolve;
    }

    internal IReadOnlyDictionary<string, string> Environment(IImage emulator, IReadOnlyDictionary<string, string> env, IReadOnlyDictionary<string, string>? explicitEnvironment = null)
    {
        var images = _images ?? Catalog(emulator);
        var explicitSettings = explicitEnvironment ?? env;
        var result = new Dictionary<string, string>();
        var registries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in images)
        {
            var token = ServiceToken(pair.Key);
            if (!Applies(token, pair.Key, env))
            {
                continue;
            }

            IImage image;
            if (env.TryGetValue(pair.Key, out var explicitImage)
                && (explicitSettings.ContainsKey(pair.Key)
                    || !TypedDefaults.TryGetValue(pair.Key, out var defaultImage)
                    || explicitImage != defaultImage))
            {
                // Raw settings and nondefault typed images are authoritative, including mirrored images.
                image = new DockerImage(explicitImage);
            }
            else
            {
                // Typed defaults are generated values. Keep the catalog tied to the emulator version,
                // especially Artemis, whose patched jars must match legacy images.
                image = Substitute(new DockerImage(pair.Value));
                result[pair.Key] = image.FullName;
            }

            registries.Add(image.GetHostname() is { Length: > 0 } host ? host : "docker.io");
        }

        var index = 0;
        var resolvedRegistries = new Dictionary<string, SidecarRegistryCredentials?>(StringComparer.OrdinalIgnoreCase);
        foreach (var registry in registries)
        {
            var normalized = DockerSidecarCredentials.Normalize(registry);
            // Floci matches the literal image registry, while credential lookup shares Hub aliases.
            if (env.Any(pair => pair.Key.StartsWith(CredentialsPrefix, StringComparison.Ordinal)
                && pair.Key.EndsWith("__SERVER", StringComparison.Ordinal)
                && string.Equals(RegistryHost(pair.Value), registry, StringComparison.OrdinalIgnoreCase)))
            {
                if (registry == "docker.io")
                {
                    QualifyGeneratedHubImages(result);
                }
                continue;
            }

            if (!resolvedRegistries.TryGetValue(normalized, out var credentials))
            {
                credentials = _credentials(normalized);
                resolvedRegistries[normalized] = credentials;
            }
            if (credentials is null)
            {
                continue;
            }

            while (env.Keys.Concat(result.Keys).Any(key => key.StartsWith(CredentialsPrefix + index + "__", StringComparison.Ordinal)))
            {
                index++;
            }

            if (registry == "docker.io")
            {
                QualifyGeneratedHubImages(result);
            }

            var prefix = CredentialsPrefix + index + "__";
            result[prefix + "SERVER"] = registry;
            result[prefix + "USERNAME"] = credentials.Username;
            result[prefix + "PASSWORD"] = credentials.Password;
            index++;
        }

        return result;
    }

    private static string RegistryHost(string registry) =>
        Uri.TryCreate(registry.Contains("://") ? registry : "https://" + registry, UriKind.Absolute, out var uri)
            ? uri.Authority : registry;

    private static void QualifyGeneratedHubImages(Dictionary<string, string> result)
    {
        // Only generated defaults may be rewritten; explicit images remain authoritative.
        foreach (var setting in result.Where(pair => pair.Key.StartsWith(Prefix, StringComparison.Ordinal)
            && pair.Key.EndsWith("_IMAGE", StringComparison.Ordinal)).ToArray())
        {
            var image = new DockerImage(setting.Value);
            if (string.IsNullOrEmpty(image.GetHostname()))
            {
                result[setting.Key] = new DockerImage(image.Repository, "docker.io", image.Tag, image.Digest, image.Platform).FullName;
            }
        }
    }

    internal static IImage Substitute(IImage image)
    {
        var substitution = TestcontainersSettings.ImageNameSubstitution;
        var result = substitution?.Invoke(image) ?? image;
        var prefix = TestcontainersSettings.HubImageNamePrefix;
        return string.IsNullOrEmpty(prefix) || !string.IsNullOrEmpty(result.GetHostname())
            ? result
            : new DockerImage(result.Repository, result.Registry, result.Tag, result.Digest, result.Platform, prefix);
    }

    private static string ServiceToken(string key)
    {
        var tokens = AzCloud.Descriptor.SocketServices.Select(service => service.Token).Concat(new[] { "SEARCH" });
        var token = tokens.OrderByDescending(value => value.Length)
            .FirstOrDefault(value => key.StartsWith(Prefix + value + "_", StringComparison.Ordinal));
        if (token is null || !key.EndsWith("_IMAGE", StringComparison.Ordinal))
        {
            throw new ArgumentException("A sidecar image catalog key must be a supported FLOCI_AZ_SERVICES_*_IMAGE setting.");
        }

        return token;
    }

    private static bool Applies(string token, string key, IReadOnlyDictionary<string, string> env)
    {
        if (token == "SEARCH")
        {
            return !Is(env, Prefix + token + "_ENABLED", "false") && !Is(env, Prefix + token + "_ENGINE_ENABLED", "false");
        }

        var descriptor = AzCloud.Descriptor with
        {
            SocketServices = AzCloud.Descriptor.SocketServices.Where(service => service.Token == token).ToArray(),
        };
        if (!descriptor.DockerSocketRequired(env))
        {
            return false;
        }

        if (key == Prefix + "EVENT_HUB_REDPANDA_IMAGE")
        {
            return Is(env, Prefix + "EVENT_HUB_KAFKA_ENABLED", "true");
        }

        if (token == "COSMOS")
        {
            return Is(env, key.Substring(0, key.Length - "IMAGE".Length) + "ENABLED", "true");
        }

        return true;
    }

    private static bool Is(IReadOnlyDictionary<string, string> env, string key, string value) =>
        env.TryGetValue(key, out var found) && string.Equals(found, value, StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyDictionary<string, string> Catalog(IImage emulator)
    {
        var stock = new DockerImage("floci/floci-az:" + emulator.Tag);
        var stockReference = emulator.Repository == stock.Repository
            && (string.IsNullOrEmpty(emulator.GetHostname()) || DockerSidecarCredentials.Normalize(emulator.GetHostname()) == "docker.io");
        var substitutedStock = Substitute(stock);
        if ((emulator.Tag != "0.20.0" && emulator.Tag != "0.18.0" && emulator.Tag != "0.15.0") || !string.IsNullOrEmpty(emulator.Digest)
            || (!stockReference && emulator.FullName != substitutedStock.FullName))
        {
            throw new InvalidOperationException("Sidecar defaults are verified for the repository's contract and pre-contract Azure image versions only. Supply an explicit images catalog for this emulator image.");
        }

        // Version-bound sources: floci-az tags 0.15.0, 0.18.0 and 0.20.0 application.yml and Cosmos engines.
        // Artemis must match this image's patched jars; never reuse this catalog for another tag.
        var artemis = emulator.Tag == "0.15.0" ? "apache/activemq-artemis:2.44.0" : "apache/artemis:2.57.0";
        var images = new Dictionary<string, string>
        {
            [Prefix + "SERVICE_BUS_ARTEMIS_IMAGE"] = artemis,
            [Prefix + "EVENT_HUB_ARTEMIS_IMAGE"] = artemis,
            [Prefix + "EVENT_HUB_REDPANDA_IMAGE"] = "redpandadata/redpanda:latest",
            [Prefix + "SQL_IMAGE"] = "mcr.microsoft.com/mssql/server:2025-latest",
            [Prefix + "POSTGRES_IMAGE"] = "postgres:17-alpine",
            [Prefix + "MYSQL_IMAGE"] = "mysql:8.0",
            [Prefix + "MARIA_DB_IMAGE"] = "mariadb:10.11",
            [Prefix + "AKS_DEFAULT_IMAGE"] = "rancher/k3s:latest",
            [Prefix + "VM_DEFAULT_IMAGE"] = "ubuntu:22.04",
            [Prefix + "REDIS_DEFAULT_IMAGE"] = "valkey/valkey:8-alpine",
            [Prefix + "ACR_DEFAULT_IMAGE"] = "registry:2",
            [Prefix + "COSMOS_ENGINES_MONGODB_IMAGE"] = "mongo:7",
            [Prefix + "COSMOS_ENGINES_POSTGRESQL_IMAGE"] = "citusdata/citus:12",
            [Prefix + "COSMOS_ENGINES_CASSANDRA_IMAGE"] = "scylladb/scylla:6.2",
            [Prefix + "COSMOS_ENGINES_GREMLIN_IMAGE"] = "tinkerpop/gremlin-server:latest",
        };
        if (emulator.Tag != "0.15.0")
        {
            images[Prefix + "SEARCH_ENGINE_IMAGE"] = "solr:10.1.0-slim";
        }

        if (emulator.Tag == "0.20.0")
        {
            images[Prefix + "EVENT_HUB_REDPANDA_IMAGE"] = "redpandadata/redpanda:v26.3.1";
            images[Prefix + "SQL_IMAGE"] = "mcr.microsoft.com/mssql/server:2025-CU11-ubuntu-24.04";
            images[Prefix + "AKS_DEFAULT_IMAGE"] = "rancher/k3s:v1.37.2-k3s1";
            images[Prefix + "COSMOS_ENGINES_GREMLIN_IMAGE"] = "tinkerpop/gremlin-server:3.7.8";
        }

        return images;
    }
}
