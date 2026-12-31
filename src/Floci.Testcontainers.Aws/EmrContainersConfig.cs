using System;
using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's EMR on EKS (EMR Containers) emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithEmrContainers(EmrContainersConfig)" />:
/// <code>
/// await using var floci = new FlociBuilder(TestImages.Floci)
///     .WithEmrContainers(new EmrContainersConfig { RunnerMode = "docker" })
///     .Build();
/// </code>
/// Only the <c>docker</c> runner mode runs job runs and managed endpoints in containers; the
/// builder mounts the Docker socket for that mode.
/// </remarks>
[PublicAPI]
public sealed record EmrContainersConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets how long, in seconds, a job run stays <c>RUNNING</c> before it completes in the
    /// <c>immediate</c> runner mode; <c>0</c> completes a job run as soon as it is submitted.
    /// Defaults to <c>0</c>.
    /// </summary>
    public int JobRunDurationSeconds { get; init; } = 0;

    /// <summary>
    /// Gets the runner mode of job runs: <c>immediate</c> (the default) follows the job run states
    /// without running anything; <c>docker</c> runs each job run's Spark job, its
    /// <c>spark-submit</c> or <c>spark-sql</c>, in a container of its release's EMR on EKS image,
    /// which needs the Docker socket.
    /// </summary>
    public string RunnerMode { get; init; } = "immediate";

    /// <summary>
    /// Gets the Docker network the containers of the <c>docker</c> runner mode join, or
    /// <see langword="null" /> (the default) to keep Floci's default.
    /// </summary>
    public string? DockerNetwork { get; init; }

    /// <summary>
    /// Gets the image a <c>docker</c> job run uses when it names no custom image, with <c>%s</c>
    /// standing for its release's container image tag, for example
    /// <c>registry.internal/emr-on-eks/spark/%s</c>, or <see langword="null" /> (the default) for
    /// the release's base image on Amazon ECR Public.
    /// </summary>
    public string? ImageTemplate { get; init; }

    /// <summary>
    /// Gets the image a managed endpoint's Jupyter Enterprise Gateway and its kernels run in, in
    /// the <c>docker</c> runner mode, with <c>%s</c> standing for the release's container image
    /// tag, or <see langword="null" /> (the default) for the release's <c>notebook-spark</c> image
    /// on Amazon ECR Public.
    /// </summary>
    public string? GatewayImageTemplate { get; init; }

    /// <summary>
    /// Gets a value indicating whether Floci removes, in the <c>docker</c> runner mode, every EMR
    /// on EKS driver a previous run of the same Floci left on the Docker daemon before its first
    /// job run starts. Turn it off when two Floci instances share a daemon with the same port and
    /// no resource namespace. Defaults to <see langword="true" />.
    /// </summary>
    public bool ReconcileContainersOnStartup { get; init; } = true;

    /// <inheritdoc />
    protected override string ServiceKey => "EMRCONTAINERS";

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
        if (GatewayImageTemplate is not null)
        {
            env[prefix + "GATEWAY_IMAGE_TEMPLATE"] = GatewayImageTemplate;
        }
        env[prefix + "RECONCILE_CONTAINERS_ON_STARTUP"] = ReconcileContainersOnStartup ? "true" : "false";
    }
}
