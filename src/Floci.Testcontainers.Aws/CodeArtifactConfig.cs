using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's CODEARTIFACT service.</summary>
[PublicAPI]
public sealed record CodeArtifactConfig : FlociServiceConfig
{
    /// <summary>Gets the maven url setting.</summary>
    public string? MavenUrl { get; init; }

    /// <summary>Gets the maven token setting.</summary>
    public string? MavenToken { get; init; }

    /// <summary>Gets the maven image setting.</summary>
    public string MavenImage { get; init; } = "dzikoysk/reposilite:3.6.3";

    /// <summary>Gets the npm image setting.</summary>
    public string NpmImage { get; init; } = "verdaccio/verdaccio:6.10.4";

    /// <summary>Gets the pypi image setting.</summary>
    public string PypiImage { get; init; } = "pypiserver/pypiserver:v2.4.2";

    /// <summary>Gets the nuget image setting.</summary>
    public string NugetImage { get; init; } = "bagetter/bagetter:1.6.5";

    /// <summary>Gets the cargo image setting.</summary>
    public string CargoImage { get; init; } = "ghcr.io/kellnr/kellnr:5.14.1";

    /// <inheritdoc />
    protected override string ServiceKey => "CODEARTIFACT";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => true;

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (MavenUrl is not null)
        {
            env[prefix + "MAVEN_URL"] = MavenUrl;
        }
        if (MavenToken is not null)
        {
            env[prefix + "MAVEN_TOKEN"] = MavenToken;
        }
        env[prefix + "MAVEN_IMAGE"] = MavenImage;
        env[prefix + "NPM_IMAGE"] = NpmImage;
        env[prefix + "PYPI_IMAGE"] = PypiImage;
        env[prefix + "NUGET_IMAGE"] = NugetImage;
        env[prefix + "CARGO_IMAGE"] = CargoImage;
    }
}
