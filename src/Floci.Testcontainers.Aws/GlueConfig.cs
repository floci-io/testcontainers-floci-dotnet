using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's Glue emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithGlue(GlueConfig)" />:
/// <code>
/// await using var floci = new FlociBuilder(TestImages.Floci)
///     .WithGlue(new GlueConfig())
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record GlueConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets how a Spark (<c>glueetl</c>) job run executes: <c>immediate</c> (the default) or
    /// <c>docker</c>, which runs the job's script in a container of <see cref="Image" /> and needs
    /// the Docker socket.
    /// </summary>
    public string RunnerMode { get; init; } = "immediate";

    /// <summary>
    /// Gets the image a <c>docker</c> job run uses. Defaults to
    /// <c>"public.ecr.aws/glue/aws-glue-libs:5"</c>.
    /// </summary>
    public string Image { get; init; } = "public.ecr.aws/glue/aws-glue-libs:5";

    /// <summary>
    /// Gets the Docker network a <c>docker</c> job run's container joins, or
    /// <see langword="null" /> (the default) to keep Floci's default.
    /// </summary>
    public string? DockerNetwork { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "GLUE";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => String.Equals(RunnerMode, "docker", StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "RUNNER_MODE"] = RunnerMode;
        env[prefix + "IMAGE"] = Image;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
    }
}
