using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Oci;

/// <summary>
/// Configuration for Floci's Functions emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs invocations on an Fn Project server sibling container, so it needs the Docker socket unless <see cref="OciMockableServiceConfig.Mock" /> is set.
/// Apply via <see cref="FlociOciBuilder.WithFunctions(OciFunctionsConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record OciFunctionsConfig : OciMockableServiceConfig
{
    /// <summary>Gets the server image setting.</summary>
    public string ServerImage { get; init; } = "fnproject/fnserver:latest";

    /// <summary>Gets the server base port setting.</summary>
    public int ServerBasePort { get; init; } = 8085;

    /// <summary>Gets the configured range size.</summary>
    public int ServerPortsCount { get; init; } = 10;

    /// <summary>Gets the startup timeout seconds setting.</summary>
    public int StartupTimeoutSeconds { get; init; } = 120;

    /// <inheritdoc />
    protected override string ServiceKey => "FUNCTIONS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "SERVER_IMAGE"] = ServerImage;
        env[prefix + "SERVER_BASE_PORT"] = ServerBasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "STARTUP_TIMEOUT_SECONDS"] = StartupTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SERVER_MAX_PORT"] = PortRange.Maximum(ServerBasePort, ServerPortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
