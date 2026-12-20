using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's SIGNER service.</summary>
[PublicAPI]
public sealed record SignerConfig : FlociServiceConfig
{
    /// <summary>Gets the mock signing jobs setting.</summary>
    public bool MockSigningJobs { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "SIGNER";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK_SIGNING_JOBS"] = MockSigningJobs ? "true" : "false";
    }
}
