using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's BigQuery emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs queries in a floci-duck sibling container, started on the first query, so it needs the Docker socket unless <see cref="GcpMockableServiceConfig.Mock" /> is set.
/// Apply via <see cref="FlociGcpBuilder.WithBigQuery(BigQueryConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record BigQueryConfig : GcpMockableServiceConfig
{
    /// <summary>Gets the upload session idle timeout seconds setting.</summary>
    public long UploadSessionIdleTimeoutSeconds { get; init; } = 604800;

    /// <summary>Gets the upload session sweep interval seconds setting.</summary>
    public long UploadSessionSweepIntervalSeconds { get; init; } = 3600;

    /// <summary>Gets the duck url setting.</summary>
    public string? DuckUrl { get; init; }

    /// <summary>Gets the duck callback url setting.</summary>
    public string? DuckCallbackUrl { get; init; }

    /// <summary>Gets the duck default image setting.</summary>
    public string DuckDefaultImage { get; init; } = "floci/floci-duck:latest";

    /// <inheritdoc />
    protected override string ServiceKey => "BIGQUERY";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock && String.IsNullOrEmpty(DuckUrl);

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "UPLOAD_SESSION_IDLE_TIMEOUT_SECONDS"] = UploadSessionIdleTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "UPLOAD_SESSION_SWEEP_INTERVAL_SECONDS"] = UploadSessionSweepIntervalSeconds.ToString(CultureInfo.InvariantCulture);
        if (DuckUrl is not null)
        {
            env[prefix + "DUCK_URL"] = DuckUrl;
        }
        if (DuckCallbackUrl is not null)
        {
            env[prefix + "DUCK_CALLBACK_URL"] = DuckCallbackUrl;
        }
        env[prefix + "DUCK_DEFAULT_IMAGE"] = DuckDefaultImage;
    }
}
