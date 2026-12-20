using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SAGEMAKER service.</summary>
[PublicAPI]
public sealed record SageMakerConfig : FlociServiceConfig
{
    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <summary>Gets the gpu enabled setting.</summary>
    public bool GpuEnabled { get; init; } = false;

    /// <summary>Gets the gpu mode setting.</summary>
    public string GpuMode { get; init; } = "cdi";

    /// <summary>Gets the gpu devices setting.</summary>
    public IReadOnlyList<string>? GpuDevices { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "SAGEMAKER";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => true;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
        env[prefix + "GPU_ENABLED"] = GpuEnabled ? "true" : "false";
        env[prefix + "GPU_MODE"] = GpuMode;
        if (GpuDevices is not null)
        {
            env[prefix + "GPU_DEVICES"] = String.Join(",", GpuDevices);
        }
    }
}
