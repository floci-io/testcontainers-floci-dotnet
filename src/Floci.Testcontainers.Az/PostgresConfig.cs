using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's POSTGRES service.</summary>
[PublicAPI]
public sealed record PostgresConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public PostgresConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the image setting.</summary>
    public string Image { get; init; } = "postgres:17-alpine";

    /// <summary>Gets the startup timeout seconds setting.</summary>
    public int StartupTimeoutSeconds { get; init; } = 60;

    /// <summary>Gets the default port setting.</summary>
    public int DefaultPort { get; init; } = 0;

    /// <inheritdoc />
    protected override string ServiceKey => "POSTGRES";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "IMAGE"] = Image;
        env[prefix + "STARTUP_TIMEOUT_SECONDS"] = StartupTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DEFAULT_PORT"] = DefaultPort.ToString(CultureInfo.InvariantCulture);
    }
}
