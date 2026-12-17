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
    private readonly IReadOnlyDictionary<string, string>? _images;
    private readonly Func<string, SidecarRegistryCredentials?> _credentials;

    internal SidecarImageSubstitution(IReadOnlyDictionary<string, string>? images, Func<string, SidecarRegistryCredentials?>? credentials)
    {
        _images = images is null ? null : images.ToDictionary(pair => pair.Key, pair => pair.Value);
        _credentials = credentials ?? DockerSidecarCredentials.Resolve;
    }

    internal IReadOnlyDictionary<string, string> Environment(IImage emulator, IReadOnlyDictionary<string, string> env)
    {
        var images = _images ?? Catalog(emulator);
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
            if (env.TryGetValue(pair.Key, out var explicitImage))
            {
                // An explicit setting is authoritative, including an already mirrored image.
                image = new DockerImage(explicitImage);
            }
            else
            {
                image = Substitute(new DockerImage(pair.Value));
                result[pair.Key] = image.FullName;
            }

            registries.Add(image.GetHostname() is { Length: > 0 } host ? host : "https://index.docker.io/v1/");
        }

        var index = 0;
        var resolvedRegistries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var registry in registries)
        {
            var normalized = DockerSidecarCredentials.Normalize(registry);
            if (!resolvedRegistries.Add(normalized))
            {
                continue;
            }
            if (env.Any(pair => pair.Key.StartsWith(CredentialsPrefix, StringComparison.Ordinal)
                && pair.Key.EndsWith("__SERVER", StringComparison.Ordinal)
                && DockerSidecarCredentials.Normalize(pair.Value) == normalized))
            {
                continue;
            }

            var credentials = _credentials(registry);
            if (credentials is null)
            {
                continue;
            }

            while (env.Keys.Concat(result.Keys).Any(key => key.StartsWith(CredentialsPrefix + index + "__", StringComparison.Ordinal)))
            {
                index++;
            }

            var forwardedRegistry = registry;
            if (normalized == "docker.io")
            {
                // The emulator matches auth against an image's explicit registry segment.
                // Qualify only generated defaults; explicit caller images remain authoritative.
                foreach (var setting in result.Where(pair => pair.Key.StartsWith(Prefix, StringComparison.Ordinal)
                    && pair.Key.EndsWith("_IMAGE", StringComparison.Ordinal)).ToArray())
                {
                    var image = new DockerImage(setting.Value);
                    if (string.IsNullOrEmpty(image.GetHostname()))
                    {
                        result[setting.Key] = new DockerImage(image.Repository, "docker.io", image.Tag, image.Digest, image.Platform).FullName;
                    }
                }

                forwardedRegistry = "docker.io";
            }

            var prefix = CredentialsPrefix + index + "__";
            result[prefix + "SERVER"] = forwardedRegistry;
            result[prefix + "USERNAME"] = credentials.Username;
            result[prefix + "PASSWORD"] = credentials.Password;
            index++;
        }

        return result;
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
        if ((emulator.Tag != "0.18.0" && emulator.Tag != "0.15.0") || !string.IsNullOrEmpty(emulator.Digest))
        {
            throw new InvalidOperationException("Sidecar defaults are verified for the repository's contract and pre-contract Azure image versions only. Supply an explicit images catalog for this emulator version.");
        }

        // Version-bound sources: floci-az tags 0.15.0 and 0.18.0 application.yml and Cosmos engines.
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
        if (emulator.Tag == "0.18.0")
        {
            images[Prefix + "SEARCH_ENGINE_IMAGE"] = "solr:10.1.0-slim";
        }

        return images;
    }
}
