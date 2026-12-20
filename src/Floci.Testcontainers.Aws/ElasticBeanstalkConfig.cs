using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's ELASTICBEANSTALK service.</summary>
[PublicAPI]
public sealed record ElasticBeanstalkConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "ELASTICBEANSTALK";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
