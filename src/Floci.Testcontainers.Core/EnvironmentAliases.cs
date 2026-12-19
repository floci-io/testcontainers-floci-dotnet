using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Floci.Testcontainers.Core;

/// <summary>Canonical settings and identity aliases retained for older emulator images.</summary>
public static class EnvironmentAliases
{
    private static readonly IReadOnlyDictionary<string, string> Aliases = new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
    {
        ["FLOCI_DOCKER_NETWORK"] = "FLOCI_SERVICES_DOCKER_NETWORK",
        ["FLOCI_AZ_DOCKER_NETWORK"] = "FLOCI_AZ_SERVICES_DOCKER_NETWORK",
        ["FLOCI_GCP_DOCKER_NETWORK"] = "FLOCI_GCP_SERVICES_DOCKER_NETWORK",
        ["FLOCI_OCI_DOCKER_NETWORK"] = "FLOCI_OCI_SERVICES_DOCKER_NETWORK",
        ["FLOCI_DOCKER_HOST_OVERRIDE"] = "FLOCI_SERVICES_LAMBDA_DOCKER_HOST_OVERRIDE",
        ["FLOCI_AZ_DOCKER_HOST_OVERRIDE"] = "FLOCI_AZ_SERVICES_FUNCTIONS_DOCKER_HOST_OVERRIDE",
        ["FLOCI_TLS_HTTPS_PORT"] = "FLOCI_TLS_AWS_HTTPS_PORT"
    });

    /// <summary>The complete immutable runtime mapping for contract verification.</summary>
    internal static IReadOnlyDictionary<string, string> RuntimeAliases => Aliases;

    /// <summary>Whether a key is a canonical setting with an alias, or that alias.</summary>
    public static bool IsAliased(string key) => Aliases.ContainsKey(key) || Aliases.Values.Contains(key);

    /// <summary>Expands both names, preferring the canonical value when both are supplied.</summary>
    public static IReadOnlyDictionary<string, string> Expand(IReadOnlyDictionary<string, string> environment)
    {
        if (!environment.Keys.Any(IsAliased))
        {
            return environment;
        }

        var result = environment.ToDictionary(entry => entry.Key, entry => entry.Value);
        foreach (var pair in Aliases)
        {
            if (environment.TryGetValue(pair.Key, out var value) || environment.TryGetValue(pair.Value, out value))
            {
                result[pair.Key] = value;
                result[pair.Value] = value;
            }
        }

        return result;
    }
}
