using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Oci;

/// <summary>Configuration for Floci's PostgreSQL database service.</summary>
/// <remarks>
/// The service launches real PostgreSQL containers by default, so the builder mounts the Docker socket.
/// Set <see cref="OciMockableServiceConfig.Mock" /> to true for control-plane responses without containers.
/// Apply via <see cref="FlociOciBuilder.WithPsql(PsqlConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record PsqlConfig : OciMockableServiceConfig
{
    /// <summary>Gets the image setting.</summary>
    public string Image { get; init; } = "postgres:{major}-alpine";

    /// <summary>Gets the base port setting.</summary>
    public int BasePort { get; init; } = 15432;

    /// <summary>Gets the configured range size.</summary>
    public int PortsCount { get; init; } = 10;

    /// <summary>Gets the ready timeout seconds setting.</summary>
    public int ReadyTimeoutSeconds { get; init; } = 120;

    /// <inheritdoc />
    protected override string ServiceKey => "PSQL";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "IMAGE"] = Image;
        env[prefix + "BASE_PORT"] = BasePort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "READY_TIMEOUT_SECONDS"] = ReadyTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "MAX_PORT"] = PortRange.Maximum(BasePort, PortsCount).ToString(CultureInfo.InvariantCulture);
    }
}
