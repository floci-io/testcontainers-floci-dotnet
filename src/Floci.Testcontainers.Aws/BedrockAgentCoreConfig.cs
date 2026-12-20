using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's BEDROCK_AGENT_CORE service.</summary>
[PublicAPI]
public sealed record BedrockAgentCoreConfig : FlociServiceConfig
{
    /// <summary>Gets the invoke response setting.</summary>
    public string InvokeResponse { get; init; } = "{\"output\":\"yes\"}";

    /// <summary>Gets the validate runtime exists setting.</summary>
    public bool ValidateRuntimeExists { get; init; } = false;

    /// <summary>Gets the harness echo prefix setting.</summary>
    public string HarnessEchoPrefix { get; init; } = "You said: ";

    /// <summary>Gets the harness empty reply setting.</summary>
    public string HarnessEmptyReply { get; init; } = "No user message was supplied.";

    /// <inheritdoc />
    protected override string ServiceKey => "BEDROCK_AGENT_CORE";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "INVOKE_RESPONSE"] = InvokeResponse;
        env[prefix + "VALIDATE_RUNTIME_EXISTS"] = ValidateRuntimeExists ? "true" : "false";
        env[prefix + "HARNESS_ECHO_PREFIX"] = HarnessEchoPrefix;
        env[prefix + "HARNESS_EMPTY_REPLY"] = HarnessEmptyReply;
    }
}
