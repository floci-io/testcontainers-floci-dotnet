using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Cloud Run emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each service revision and job task as a sibling container, so it needs the Docker socket unless <see cref="GcpMockableServiceConfig.Mock" /> is set.
/// Apply via <see cref="FlociGcpBuilder.WithCloudRun(CloudRunConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record CloudRunConfig : GcpMockableServiceConfig
{
    /// <summary>Gets the execution default port setting.</summary>
    public int DefaultPort { get; init; } = 8080;

    /// <summary>Gets the execution startup timeout setting.</summary>
    public TimeSpan StartupTimeout { get; init; } = TimeSpan.FromSeconds(240);

    /// <summary>Gets the execution request timeout setting.</summary>
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(300);

    /// <summary>Gets the execution operation timeout setting.</summary>
    public TimeSpan OperationTimeout { get; init; } = TimeSpan.FromSeconds(300);

    /// <summary>Gets the execution cleanup timeout setting.</summary>
    public TimeSpan CleanupTimeout { get; init; } = TimeSpan.FromSeconds(15);

    /// <summary>Gets the execution url host suffix setting.</summary>
    public string? UrlHostSuffix { get; init; }

    /// <summary>Gets the execution max worker instances setting.</summary>
    public int MaxWorkerInstances { get; init; } = 1;

    /// <summary>Gets the execution security opts setting.</summary>
    public IReadOnlyList<string>? SecurityOpts { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "CLOUDRUN";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "EXECUTION_DEFAULT_PORT"] = DefaultPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "EXECUTION_STARTUP_TIMEOUT"] = Format(StartupTimeout);
        env[prefix + "EXECUTION_REQUEST_TIMEOUT"] = Format(RequestTimeout);
        env[prefix + "EXECUTION_OPERATION_TIMEOUT"] = Format(OperationTimeout);
        env[prefix + "EXECUTION_CLEANUP_TIMEOUT"] = Format(CleanupTimeout);
        if (UrlHostSuffix is not null)
        {
            env[prefix + "EXECUTION_URL_HOST_SUFFIX"] = UrlHostSuffix;
        }
        env[prefix + "EXECUTION_MAX_WORKER_INSTANCES"] = MaxWorkerInstances.ToString(CultureInfo.InvariantCulture);
        if (SecurityOpts is not null)
        {
            env[prefix + "EXECUTION_SECURITY_OPTS"] = String.Join(",", SecurityOpts);
        }
    }

    private static string Format(TimeSpan value) => value.Ticks % TimeSpan.TicksPerSecond == 0
        ? ((long)value.TotalSeconds).ToString(CultureInfo.InvariantCulture) + "s"
        : ((long)value.TotalMilliseconds).ToString(CultureInfo.InvariantCulture) + "ms";
}
