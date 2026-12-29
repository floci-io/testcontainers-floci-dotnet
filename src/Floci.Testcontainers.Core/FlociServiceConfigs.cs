using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Core;

/// <summary>
/// The per-service configs applied to a builder, at most one per service: applying a config
/// replaces the one applied before for the same service, with everything it had set.
/// </summary>
/// <remarks>
/// A Testcontainers configuration can only add environment variables, never take one back. So
/// the cloud builders do not write a config's variables when it is applied; they keep the config
/// here, and write the variables of the surviving configs when the container is built. A
/// variable the caller set explicitly (<c>WithEnvironment</c>) always wins over a config's,
/// whichever came first.
/// </remarks>
[PublicAPI]
public sealed class FlociServiceConfigs
{
    private readonly IReadOnlyDictionary<string, FlociServiceConfig> _configs;

    private FlociServiceConfigs(IReadOnlyDictionary<string, FlociServiceConfig> configs)
    {
        _configs = configs;
    }

    /// <summary>Gets the empty set.</summary>
    public static FlociServiceConfigs Empty { get; } = new(new Dictionary<string, FlociServiceConfig>());

    /// <summary>
    /// Returns this set with <paramref name="config" /> in the place of the config of the same
    /// service, if there was one.
    /// </summary>
    /// <param name="config">The service configuration.</param>
    /// <returns>The new set.</returns>
    public FlociServiceConfigs With(FlociServiceConfig config)
    {
        return new FlociServiceConfigs(new Dictionary<string, FlociServiceConfig>(Copy(_configs)) { [config.EnvPrefix] = config });
    }

    /// <summary>Gets the surviving service settings by environment prefix.</summary>
    internal FlociServiceConfig? Get(string prefix) => _configs.TryGetValue(prefix, out var config) ? config : null;

    /// <summary>
    /// Merges two sets the way builder configurations are merged: a service configured in
    /// <paramref name="newValue" /> replaces the same service in <paramref name="oldValue" />.
    /// </summary>
    /// <param name="oldValue">The older set.</param>
    /// <param name="newValue">The newer set.</param>
    /// <returns>The merged set.</returns>
    public static FlociServiceConfigs Combine(FlociServiceConfigs oldValue, FlociServiceConfigs newValue)
    {
        if (newValue._configs.Count == 0)
        {
            return oldValue;
        }

        var merged = Copy(oldValue._configs);
        foreach (var entry in newValue._configs)
        {
            merged[entry.Key] = entry.Value;
        }

        return new FlociServiceConfigs(merged);
    }

    /// <summary>
    /// Returns the container environment these configs lead to: their variables, with
    /// <paramref name="explicitEnvironment" /> on top.
    /// </summary>
    /// <param name="explicitEnvironment">The variables set on the builder directly.</param>
    /// <returns>The effective environment.</returns>
    public IReadOnlyDictionary<string, string> Environment(IReadOnlyDictionary<string, string> explicitEnvironment)
    {
        if (_configs.Count == 0)
        {
            return EnvironmentAliases.Expand(explicitEnvironment);
        }

        var environment = new Dictionary<string, string>();
        foreach (var config in Ordered())
        {
            foreach (var entry in config.BuildEnvironment())
            {
                environment[entry.Key] = entry.Value;
            }
        }

        environment = EnvironmentAliases.Expand(environment).ToDictionary(entry => entry.Key, entry => entry.Value);
        foreach (var entry in EnvironmentAliases.Expand(explicitEnvironment))
        {
            environment[entry.Key] = entry.Value;
        }

        return environment;
    }

    /// <summary>
    /// Gets the host ports the enabled configs need published 1:1.
    /// </summary>
    public IReadOnlyCollection<int> FixedHostPorts =>
        Ordered().Where(config => config.Enabled).SelectMany(config => config.FixedHostPorts).Distinct().ToArray();

    /// <summary>Gets fixed ports from final settings, including raw service enable/disable.</summary>
    internal IEnumerable<int> EffectiveFixedHostPorts(IReadOnlyDictionary<string, string> environment) =>
        Ordered().Where(config => config.IsEffectivelyEnabled(environment)).SelectMany(config => config.EffectiveFixedHostPorts(environment)).Distinct();

    /// <summary>Gets file copies for the surviving enabled configurations.</summary>
    internal IEnumerable<KeyValuePair<string, byte[]>> ResourceMappings =>
        Ordered().Where(config => config.Enabled).SelectMany(config => config.ResourceMappings);

    /// <summary>Gets additional emulator listener ports using explicit overrides.</summary>
    internal IEnumerable<int> RandomHostPorts(IReadOnlyDictionary<string, string> environment) =>
        Ordered().Where(config => config.IsEffectivelyEnabled(environment)).SelectMany(config => config.RandomHostPorts(environment)).Distinct();

    /// <summary>Gets only inline files whose destination remains owned by their typed config.</summary>
    internal IEnumerable<KeyValuePair<string, byte[]>> EffectiveResourceMappings(
        IReadOnlyDictionary<string, string> environment, IReadOnlyDictionary<string, string> explicitEnvironment)
    {
        var owners = new Dictionary<string, string>(StringComparer.Ordinal);
        var files = new List<KeyValuePair<string, byte[]>>();
        foreach (var config in Ordered().Where(config => config.IsEffectivelyEnabled(environment)))
        {
            foreach (var file in config.ResourceMappings)
            {
                var key = config.ResourceEnvironmentKey;
                if (key is not null && (explicitEnvironment.ContainsKey(key)
                    || !environment.TryGetValue(key, out var destination) || destination != file.Key))
                {
                    continue;
                }
                var owner = key ?? config.GetType().Name;
                if (owners.TryGetValue(file.Key, out var other))
                {
                    throw new InvalidOperationException(
                        $"Inline files for {other} and {owner} both target {file.Key}; give each a distinct container path.");
                }
                owners.Add(file.Key, owner);
                files.Add(file);
            }
        }
        return files;
    }

    /// <summary>Gets keys explicitly assigned by surviving enabled typed configs.</summary>
    internal IEnumerable<string> ExplicitEnvironmentKeys =>
        Ordered().Where(config => config.Enabled).SelectMany(config => config.ExplicitEnvironmentKeys);

    private IEnumerable<FlociServiceConfig> Ordered() =>
        _configs.OrderBy(entry => entry.Key, StringComparer.Ordinal).Select(entry => entry.Value);

    private static Dictionary<string, FlociServiceConfig> Copy(IReadOnlyDictionary<string, FlociServiceConfig> configs)
    {
        var copy = new Dictionary<string, FlociServiceConfig>();
        foreach (var entry in configs)
        {
            copy[entry.Key] = entry.Value;
        }

        return copy;
    }
}
