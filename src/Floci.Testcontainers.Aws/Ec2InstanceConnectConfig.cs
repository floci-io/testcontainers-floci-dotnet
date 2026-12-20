using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's EC2INSTANCECONNECT service.</summary>
[PublicAPI]
public sealed record Ec2InstanceConnectConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "EC2INSTANCECONNECT";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
