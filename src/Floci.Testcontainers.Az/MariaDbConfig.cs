using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Configuration for Floci's MARIA_DB service.</summary>
[PublicAPI]
public sealed record MariaDbConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public MariaDbConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the image setting.</summary>
    public string Image { get; init; } = "mariadb:10.11";

    /// <summary>Gets the startup timeout seconds setting.</summary>
    public int StartupTimeoutSeconds { get; init; } = 60;

    /// <summary>Gets the default port setting.</summary>
    public int DefaultPort { get; init; } = 0;

    /// <inheritdoc />
    protected override string ServiceKey => "MARIA_DB";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        base.AddSettings(env, prefix);
        env[prefix + "IMAGE"] = Image;
        env[prefix + "STARTUP_TIMEOUT_SECONDS"] = StartupTimeoutSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "DEFAULT_PORT"] = DefaultPort.ToString(CultureInfo.InvariantCulture);
    }
}
