using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Blob Storage emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociAzBuilder.WithBlob(BlobConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record BlobConfig : AzServiceConfig
{
    /// <summary>Gets the hierarchical namespace accounts setting.</summary>
    public IReadOnlyList<string> HierarchicalNamespaceAccounts { get; init; } = new[] { "devstoreaccount1" };

    /// <inheritdoc />
    protected override string ServiceKey => "BLOB";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "HIERARCHICAL_NAMESPACE_ACCOUNTS"] = String.Join(",", HierarchicalNamespaceAccounts);
    }
}
