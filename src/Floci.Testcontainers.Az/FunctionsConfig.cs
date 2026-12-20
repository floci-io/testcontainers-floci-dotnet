using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's FUNCTIONS service.</summary>
[PublicAPI]
public sealed record FunctionsConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the nonmock Functions defaults.</summary>
    public FunctionsConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the code path setting.</summary>
    public string? CodePath { get; init; }

    /// <summary>Gets the ephemeral setting.</summary>
    public bool Ephemeral { get; init; } = false;

    /// <summary>Gets the container idle timeout seconds setting.</summary>
    public int ContainerIdleTimeoutSeconds { get; init; } = 300;

    /// <summary>Gets the configured range size.</summary>
    public string? DockerHostOverride { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "FUNCTIONS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        if (CodePath is not null)
        {
            env[prefix + "CODE_PATH"] = CodePath;
        }
        env[prefix + "EPHEMERAL"] = Ephemeral ? "true" : "false";
        env[prefix + "CONTAINER_IDLE_TIMEOUT_SECONDS"] = ContainerIdleTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        if (DockerHostOverride is not null) { env["FLOCI_AZ_DOCKER_HOST_OVERRIDE"] = DockerHostOverride; }
    }
}
