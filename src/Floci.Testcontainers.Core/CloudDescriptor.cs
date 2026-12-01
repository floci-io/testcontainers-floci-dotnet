using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Core;

/// <summary>
/// A service that spawns sibling containers and therefore needs the host Docker socket.
/// </summary>
/// <param name="Token">The SCREAMING_SNAKE name in <c>&lt;prefix&gt;SERVICES_&lt;Token&gt;_ENABLED</c>.</param>
/// <param name="Mockable">Whether <c>&lt;prefix&gt;SERVICES_&lt;Token&gt;_MOCK=true</c> means no containers are spawned.</param>
/// <param name="ModeSetting">
/// For services whose container use depends on a mode instead of a mock flag (e.g. Batch's
/// <c>RUNNER_MODE</c>): the setting that selects the mode. The socket is needed only when it is
/// set to something other than <paramref name="InProcessMode" />; an unset mode means the emulator
/// default, which is in-process.
/// </param>
/// <param name="InProcessMode">The mode value that spawns no containers.</param>
[PublicAPI]
public sealed record SocketService(string Token, bool Mockable = false, string? ModeSetting = null, string? InProcessMode = null)
{
    /// <summary>
    /// Gets the name of the mock flag of a <see cref="Mockable" /> service. Defaults to <c>MOCK</c>,
    /// the AWS emulator's name; the Azure emulator calls it <c>MOCKED</c>.
    /// </summary>
    public string MockSetting { get; init; } = "MOCK";

    /// <summary>
    /// Gets a value indicating whether the emulator mocks the service unless told otherwise, so
    /// an unset mock flag means no containers are spawned. Defaults to <see langword="false" />.
    /// </summary>
    public bool MockedByDefault { get; init; }

    /// <summary>
    /// Gets an extra condition for services whose container use depends on more than a mock flag
    /// or a mode (e.g. Azure SQL's data-plane provider). It is asked once the service is known to
    /// be enabled and not mocked, receives a lookup from one of the service's setting names (the
    /// part after <c>&lt;prefix&gt;SERVICES_&lt;Token&gt;_</c>) to its value, or <see langword="null" />
    /// when unset, and returns whether the socket is needed. It replaces the
    /// <see cref="ModeSetting" /> check.
    /// </summary>
    public Func<Func<string, string?>, bool>? Condition { get; init; }
}

/// <summary>
/// The facts that tell one Floci emulator apart from another, as data. A cloud package
/// (<c>Floci.Testcontainers.Aws</c>, <c>.Az</c>, <c>.Gcp</c>, <c>.Oci</c>) is this descriptor plus its
/// own service configs and connection helpers.
/// </summary>
/// <param name="Name">Short cloud name, e.g. <c>aws</c>.</param>
/// <param name="Port">The emulator's single edge port.</param>
/// <param name="EnvPrefix">Prefix of every setting, e.g. <c>FLOCI_</c> or <c>FLOCI_AZ_</c>.</param>
/// <param name="LegacyPaths">
/// The control-plane paths of the cloud's images that predate the <c>/_floci</c> contract. They are
/// used only once a contract path has answered 404, see <see cref="ContractPaths" />.
/// </param>
/// <param name="SocketServices">Services that need the host Docker socket.</param>
[PublicAPI]
public sealed record CloudDescriptor(
    string Name,
    ushort Port,
    string EnvPrefix,
    ControlPlanePaths LegacyPaths,
    IReadOnlyList<SocketService> SocketServices)
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CloudDescriptor" /> record from a single health
    /// and reset path, which become its <see cref="LegacyPaths" />. The parameter names are those of
    /// the record's former primary constructor, so named-argument calls keep compiling.
    /// </summary>
    /// <param name="Name">Short cloud name, e.g. <c>aws</c>.</param>
    /// <param name="Port">The emulator's single edge port.</param>
    /// <param name="EnvPrefix">Prefix of every setting, e.g. <c>FLOCI_</c> or <c>FLOCI_AZ_</c>.</param>
    /// <param name="HealthPath">The legacy health path.</param>
    /// <param name="ResetPath">The legacy reset path, or <see langword="null" />.</param>
    /// <param name="SocketServices">Services that need the host Docker socket.</param>
    [Obsolete("Pass the legacy paths as a ControlPlanePaths; every cloud now serves the /_floci contract (ContractPaths).")]
    public CloudDescriptor(
        string Name,
        ushort Port,
        string EnvPrefix,
        string HealthPath,
        string? ResetPath,
        IReadOnlyList<SocketService> SocketServices)
        : this(Name, Port, EnvPrefix, new ControlPlanePaths(HealthPath, null, ResetPath, null), SocketServices)
    {
    }

    /// <summary>
    /// Gets the control-plane paths every Floci emulator serves under <c>/_floci</c> (floci/floci
    /// 2.6.0, floci-az 0.18.0, floci-gcp 0.14.0, floci-oci 0.7.0 and later). They are tried first;
    /// a 404 on one marks the image as older, and the container switches to <see cref="LegacyPaths" />.
    /// </summary>
    public ControlPlanePaths ContractPaths => ControlPlanePaths.Contract;

    /// <summary>
    /// Gets the legacy health path, <see cref="ControlPlanePaths.Health" /> of <see cref="LegacyPaths" />:
    /// the path this property named before the <c>/_floci</c> contract. Setting it in an initializer
    /// or a <c>with</c> expression replaces that path.
    /// </summary>
    [Obsolete("Use LegacyPaths.Health, or ContractPaths.Health for images that serve the /_floci contract.")]
    public string HealthPath
    {
        get => LegacyPaths.Health;
        init => LegacyPaths = LegacyPaths with { Health = value };
    }

    /// <summary>
    /// Gets the legacy reset path, <see cref="ControlPlanePaths.Reset" /> of <see cref="LegacyPaths" />,
    /// or <see langword="null" />: the path this property named before the <c>/_floci</c> contract.
    /// Setting it in an initializer or a <c>with</c> expression replaces that path.
    /// </summary>
    [Obsolete("Use LegacyPaths.Reset, or ContractPaths.Reset for images that serve the /_floci contract.")]
    public string? ResetPath
    {
        get => LegacyPaths.Reset;
        init => LegacyPaths = LegacyPaths with { Reset = value };
    }

    /// <summary>Deconstructs the descriptor into the values of the former primary constructor.</summary>
    /// <param name="Name">Short cloud name.</param>
    /// <param name="Port">The emulator's single edge port.</param>
    /// <param name="EnvPrefix">Prefix of every setting.</param>
    /// <param name="HealthPath">The legacy health path.</param>
    /// <param name="ResetPath">The legacy reset path, or <see langword="null" />.</param>
    /// <param name="SocketServices">Services that need the host Docker socket.</param>
    [Obsolete("Deconstruct into LegacyPaths instead of HealthPath and ResetPath.")]
    public void Deconstruct(
        out string Name,
        out ushort Port,
        out string EnvPrefix,
        out string HealthPath,
        out string? ResetPath,
        out IReadOnlyList<SocketService> SocketServices)
    {
        Name = this.Name;
        Port = this.Port;
        EnvPrefix = this.EnvPrefix;
        HealthPath = LegacyPaths.Health;
        ResetPath = LegacyPaths.Reset;
        SocketServices = this.SocketServices;
    }

    /// <summary>
    /// Gets the product name that goes with a cloud name, as the emulator reports it in its health
    /// <c>cloud</c> field: <c>floci (aws)</c> for <c>aws</c>, otherwise <c>floci-&lt;cloud&gt;</c>.
    /// </summary>
    /// <param name="cloud">A cloud name, e.g. <c>az</c>.</param>
    /// <returns>The product name, e.g. <c>floci-az</c>.</returns>
    public static string ProductName(string cloud) =>
        string.Equals(cloud, "aws", StringComparison.Ordinal) ? "floci (aws)" : "floci-" + cloud;

    /// <summary>Gets the env var naming the Docker network sibling containers join.</summary>
    public string NetworkEnv => EnvPrefix + "SERVICES_DOCKER_NETWORK";

    /// <summary>Gets the env var that prefixes sibling container names, keeping parallel runs apart.</summary>
    public string ResourceNamespaceEnv => EnvPrefix + "DOCKER_RESOURCE_NAMESPACE";

    /// <summary>Gets the env var that makes the emulator serve HTTPS next to HTTP on its port.</summary>
    public string TlsEnabledEnv => EnvPrefix + "TLS_ENABLED";

    /// <summary>Returns whether TLS is enabled in <paramref name="env" />. It is off by default.</summary>
    /// <param name="env">The container environment, as it will be when the container starts.</param>
    /// <returns><see langword="true" /> when the emulator will serve HTTPS.</returns>
    public bool TlsEnabled(IReadOnlyDictionary<string, string> env)
    {
        return env.TryGetValue(TlsEnabledEnv, out var enabled) && string.Equals(enabled, "true", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Gets the env var of one service setting, e.g. <c>ServiceEnv("SQS", "ENABLED")</c>.</summary>
    /// <param name="token">The service token.</param>
    /// <param name="setting">The setting name.</param>
    /// <returns>The fully qualified env var name.</returns>
    public string ServiceEnv(string token, string setting) => EnvPrefix + "SERVICES_" + token + "_" + setting;

    /// <summary>
    /// Returns whether any enabled socket service in <paramref name="env" /> spawns sibling containers.
    /// A missing <c>_ENABLED</c> key means enabled, which is Floci's default.
    /// </summary>
    /// <param name="env">The container environment, as it will be when the container starts.</param>
    /// <returns><see langword="true" /> when the host Docker socket is needed.</returns>
    public bool DockerSocketRequired(IReadOnlyDictionary<string, string> env)
    {
        return SocketServices.Any(svc => NeedsSocket(svc, env));
    }

    /// <summary>Returns a unique resource namespace such as <c>tc-1a2b3c4d</c>.</summary>
    /// <returns>The namespace.</returns>
    public static string NewNamespace() => "tc-" + Guid.NewGuid().ToString("N").Substring(0, 8);

    private bool NeedsSocket(SocketService svc, IReadOnlyDictionary<string, string> env)
    {
        if (env.TryGetValue(ServiceEnv(svc.Token, "ENABLED"), out var enabled)
            && !string.Equals(enabled, "true", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (svc.Mockable)
        {
            var mocked = env.TryGetValue(ServiceEnv(svc.Token, svc.MockSetting), out var mock)
                ? string.Equals(mock, "true", StringComparison.OrdinalIgnoreCase)
                : svc.MockedByDefault;
            if (mocked)
            {
                return false;
            }
        }

        if (svc.Condition is not null)
        {
            return svc.Condition(setting => env.TryGetValue(ServiceEnv(svc.Token, setting), out var value) ? value : null);
        }

        if (svc.ModeSetting is not null)
        {
            return env.TryGetValue(ServiceEnv(svc.Token, svc.ModeSetting), out var mode)
                && !string.Equals(mode, svc.InProcessMode, StringComparison.OrdinalIgnoreCase);
        }

        return true;
    }
}
