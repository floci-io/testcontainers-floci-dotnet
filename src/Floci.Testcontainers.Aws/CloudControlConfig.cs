using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CLOUDCONTROL service.</summary>
[PublicAPI]
public sealed record CloudControlConfig : FlociServiceConfig
{
    /// <summary>Gets the create worker threads setting.</summary>
    public int CreateWorkerThreads { get; init; } = 4;

    /// <summary>Gets the create queue capacity setting.</summary>
    public int CreateQueueCapacity { get; init; } = 64;

    /// <inheritdoc />
    protected override string ServiceKey => "CLOUDCONTROL";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "CREATE_WORKER_THREADS"] = CreateWorkerThreads.ToString(CultureInfo.InvariantCulture);
        env[prefix + "CREATE_QUEUE_CAPACITY"] = CreateQueueCapacity.ToString(CultureInfo.InvariantCulture);
    }
}
