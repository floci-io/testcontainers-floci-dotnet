using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Cloud Storage emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociGcpBuilder.WithGcs(GcsConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record GcsConfig : GcpServiceConfig
{
    /// <summary>Gets the upload session idle timeout seconds setting.</summary>
    public long UploadSessionIdleTimeoutSeconds { get; init; } = 604800;

    /// <summary>Gets the upload session sweep interval seconds setting.</summary>
    public long UploadSessionSweepIntervalSeconds { get; init; } = 3600;

    /// <summary>Gets the soft delete sweep interval seconds setting.</summary>
    public long SoftDeleteSweepIntervalSeconds { get; init; } = 3600;

    /// <inheritdoc />
    protected override string ServiceKey => "GCS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "UPLOAD_SESSION_IDLE_TIMEOUT_SECONDS"] = UploadSessionIdleTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "UPLOAD_SESSION_SWEEP_INTERVAL_SECONDS"] = UploadSessionSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SOFT_DELETE_SWEEP_INTERVAL_SECONDS"] = SoftDeleteSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
    }
}
