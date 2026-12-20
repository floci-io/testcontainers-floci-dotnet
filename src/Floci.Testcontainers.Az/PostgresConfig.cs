using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure Database for PostgreSQL emulation.
/// </summary>
/// <remarks>
/// Unless mocked, the service runs each server as a sibling container. It is not mocked by default, so it needs the Docker socket unless mocked.
/// Apply via <see cref="FlociAzBuilder.WithPostgres(PostgresConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record PostgresConfig : AzMockableServiceConfig
{
    /// <summary>Initializes the emulator defaults.</summary>
    public PostgresConfig() : base(mockedByDefault: false) { }

    /// <summary>Gets the image setting.</summary>
    public string Image
    {
        get => _image;
        init { _image = value; _imageExplicit = true; }
    }

    private string _image = "postgres:17-alpine";
    private bool _imageExplicit;

    /// <summary>Gets the startup timeout seconds setting.</summary>
    public int StartupTimeoutSeconds { get; init; } = 60;

    /// <summary>Gets the default port setting.</summary>
    public int DefaultPort { get; init; } = 0;

    /// <inheritdoc />
    internal override IReadOnlyCollection<string> ExplicitEnvironmentKeys => new[]
    {
            _imageExplicit ? EnvPrefix + "IMAGE" : null,
    }.Where(key => key is not null).Select(key => key!).ToArray();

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
