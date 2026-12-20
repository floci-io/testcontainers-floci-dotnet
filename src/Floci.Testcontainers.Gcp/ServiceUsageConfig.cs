using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Gcp;

/// <summary>
/// Configuration for Floci's Service Usage emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociGcpBuilder.WithServiceUsage(ServiceUsageConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record ServiceUsageConfig : GcpServiceConfig
{
    /// <summary>Gets the enforcement enabled setting.</summary>
    public bool EnforcementEnabled { get; init; } = false;

    /// <summary>Gets the default enabled setting.</summary>
    public IReadOnlyList<string> DefaultEnabled { get; init; } = new[] { "analyticshub.googleapis.com", "apptopology.googleapis.com", "bigquery.googleapis.com",
            "bigqueryconnection.googleapis.com", "bigquerydatapolicy.googleapis.com",
            "bigquerydatatransfer.googleapis.com", "bigquerymigration.googleapis.com",
            "bigqueryreservation.googleapis.com", "bigquerystorage.googleapis.com", "cloudapis.googleapis.com",
            "cloudtrace.googleapis.com", "dataform.googleapis.com", "dataplex.googleapis.com",
            "datastore.googleapis.com", "logging.googleapis.com", "monitoring.googleapis.com",
            "servicemanagement.googleapis.com", "serviceusage.googleapis.com", "sql-component.googleapis.com",
            "storage-api.googleapis.com", "storage-component.googleapis.com", "storage.googleapis.com",
            "telemetry.googleapis.com" };

    /// <inheritdoc />
    protected override string ServiceKey => "SERVICEUSAGE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "ENFORCEMENT_ENABLED"] = EnforcementEnabled ? "true" : "false";
        env[prefix + "DEFAULT_ENABLED"] = String.Join(",", DefaultEnabled);
    }
}
