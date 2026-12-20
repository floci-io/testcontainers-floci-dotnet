using System.Collections.Generic;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's BEDROCK_AGENT_CORE_CONTROL service.</summary>
[PublicAPI]
public sealed record BedrockAgentCoreControlConfig : FlociServiceConfig
{
    /// <inheritdoc />
    protected override string ServiceKey => "BEDROCK_AGENT_CORE_CONTROL";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        // This service exposes only its enabled switch.
    }
}
