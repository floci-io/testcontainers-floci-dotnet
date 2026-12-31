using System;
using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's EMR (Elastic MapReduce) emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithEmr(EmrConfig)" />:
/// <code>
/// await using var floci = new FlociBuilder(TestImages.Floci)
///     .WithEmr(new EmrConfig { DefaultReleaseLabel = "emr-7.5.0" })
///     .Build();
/// </code>
/// EMR executes no jobs in the default immediate runner mode. Setting
/// <c>FLOCI_SERVICES_EMR_RUNNER_MODE=docker</c> through <c>WithEnvironment</c> selects the
/// Docker runner; the builder automatically mounts the Docker socket for that mode.
/// </remarks>
[PublicAPI]
public sealed record EmrConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets the default EMR release label applied to new clusters. Defaults to <c>"emr-7.5.0"</c>.
    /// </summary>
    public string DefaultReleaseLabel { get; init; } = "emr-7.5.0";

    /// <summary>
    /// Gets the simulated delay in seconds before a cluster transitions to the WAITING state.
    /// Defaults to <c>0</c> (instant).
    /// </summary>
    public int ClusterStartupDelaySeconds { get; init; } = 0;

    /// <summary>
    /// Gets a value indicating whether a <c>docker</c> cluster whose <c>Applications</c> name Pig
    /// runs its Pig steps on Apache Pig, downloaded from <see cref="PigUrls" />. Defaults to
    /// <see langword="false" />.
    /// </summary>
    public bool PigEnabled { get; init; } = false;

    /// <summary>
    /// Gets where Floci downloads Apache Pig's binary distribution from, the first that answers.
    /// Defaults to the Apache Pig 0.18.0 distribution on <c>dlcdn.apache.org</c> and
    /// <c>archive.apache.org</c>.
    /// </summary>
    public IReadOnlyList<string> PigUrls { get; init; } = new[]
    {
        "https://dlcdn.apache.org/pig/pig-0.18.0/pig-0.18.0.tar.gz",
        "https://archive.apache.org/dist/pig/pig-0.18.0/pig-0.18.0.tar.gz",
    };

    /// <summary>
    /// Gets the SHA-256 of the Apache Pig distribution <see cref="PigUrls" /> name; one downloaded
    /// with another fails the step. Defaults to the SHA-256 of Apache Pig 0.18.0.
    /// </summary>
    public string PigSha256 { get; init; } = "6845adb936a3c3bcc71451765953cae4103e410ba2f6c5a47cc9becade0a434a";

    /// <summary>
    /// Gets a value indicating whether a <c>docker</c> cluster whose <c>Applications</c> name Trino
    /// runs Trino's coordinator. Defaults to <see langword="false" />.
    /// </summary>
    public bool TrinoEnabled { get; init; } = false;

    /// <summary>
    /// Gets the image Trino runs from, <c>%s</c> standing for the Trino version of the cluster's
    /// release. Defaults to <c>"trinodb/trino:%s"</c>.
    /// </summary>
    public string TrinoImage { get; init; } = "trinodb/trino:%s";

    /// <summary>
    /// Gets the memory, in MiB, of the container Trino runs in. Defaults to <c>2048</c>.
    /// </summary>
    public int TrinoMemoryMb { get; init; } = 2048;

    /// <inheritdoc />
    protected override string ServiceKey => "EMR";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "DEFAULT_RELEASE_LABEL"] = DefaultReleaseLabel;
        env[prefix + "CLUSTER_STARTUP_DELAY_SECONDS"] = ClusterStartupDelaySeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "PIG_ENABLED"] = PigEnabled ? "true" : "false";
        env[prefix + "PIG_URLS"] = String.Join(",", PigUrls);
        env[prefix + "PIG_SHA256"] = PigSha256;
        env[prefix + "TRINO_ENABLED"] = TrinoEnabled ? "true" : "false";
        env[prefix + "TRINO_IMAGE"] = TrinoImage;
        env[prefix + "TRINO_MEMORY_MB"] = TrinoMemoryMb.ToString(CultureInfo.InvariantCulture);
    }
}
