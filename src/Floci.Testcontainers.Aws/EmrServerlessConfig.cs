using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's EMRSERVERLESS service.</summary>
[PublicAPI]
public sealed record EmrServerlessConfig : FlociServiceConfig
{
    /// <summary>Gets the job run duration seconds setting.</summary>
    public int JobRunDurationSeconds { get; init; } = 0;

    /// <summary>Gets the runner mode setting.</summary>
    public string RunnerMode { get; init; } = "immediate";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <summary>Gets the image template setting.</summary>
    public string? ImageTemplate { get; init; }

    /// <summary>Gets the hive image template setting.</summary>
    public string? HiveImageTemplate { get; init; }

    /// <summary>Gets the executor containers setting.</summary>
    public int ExecutorContainers { get; init; } = 0;

    /// <summary>Gets the honour architectures setting.</summary>
    public bool HonourArchitectures { get; init; } = false;

    /// <summary>Gets the reconcile containers on startup setting.</summary>
    public bool ReconcileContainersOnStartup { get; init; } = true;

    /// <inheritdoc />
    protected override string ServiceKey => "EMRSERVERLESS";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => String.Equals(RunnerMode, "docker", StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "JOB_RUN_DURATION_SECONDS"] = JobRunDurationSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "RUNNER_MODE"] = RunnerMode;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        if (ImageTemplate is not null)
        {
            env[prefix + "IMAGE_TEMPLATE"] = ImageTemplate;
        }
        if (HiveImageTemplate is not null)
        {
            env[prefix + "HIVE_IMAGE_TEMPLATE"] = HiveImageTemplate;
        }
        env[prefix + "EXECUTOR_CONTAINERS"] = ExecutorContainers.ToString(CultureInfo.InvariantCulture);
        env[prefix + "HONOUR_ARCHITECTURES"] = HonourArchitectures ? "true" : "false";
        env[prefix + "RECONCILE_CONTAINERS_ON_STARTUP"] = ReconcileContainersOnStartup ? "true" : "false";
    }
}
