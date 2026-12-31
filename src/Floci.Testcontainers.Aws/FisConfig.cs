using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's FIS service.</summary>
[PublicAPI]
public sealed record FisConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets a value indicating whether the <c>aws:fis:inject-api-*</c> actions may target any
    /// service, not only EC2 and Kinesis. Defaults to <see langword="false" />.
    /// </summary>
    public bool InjectApiAnyService { get; init; } = false;

    /// <inheritdoc />
    protected override string ServiceKey => "FIS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "INJECT_API_ANY_SERVICE"] = InjectApiAnyService ? "true" : "false";
    }
}
