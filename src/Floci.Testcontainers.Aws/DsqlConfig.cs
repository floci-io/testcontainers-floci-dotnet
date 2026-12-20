using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's DSQL service.</summary>
[PublicAPI]
public sealed record DsqlConfig : FlociServiceConfig
{
    /// <summary>Gets the mock setting.</summary>
    public bool Mock { get; init; } = false;

    /// <summary>Gets the port setting.</summary>
    public int Port { get; init; } = 5432;

    /// <summary>Gets the endpoint suffix setting.</summary>
    public string EndpointSuffix { get; init; } = "localhost.floci.io";

    /// <summary>Gets the image setting.</summary>
    public string Image { get; init; } = "postgres:16-alpine";

    /// <summary>Gets the docker network setting.</summary>
    public string? DockerNetwork { get; init; }

    /// <inheritdoc />
    protected override string ServiceKey => "DSQL";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    // DsqlEndpoint binds this listener inside the emulator and routes each connection to
    // its cluster's PostgreSQL sibling. The database backend port itself is not exposed here.
    internal override IReadOnlyCollection<int> RandomHostPorts(IReadOnlyDictionary<string, string> environment)
    {
        var mock = environment.TryGetValue("FLOCI_SERVICES_DSQL_MOCK", out var m) ? String.Equals(m, "true", StringComparison.OrdinalIgnoreCase) : Mock;
        var enabled = !environment.TryGetValue("FLOCI_SERVICES_DSQL_ENABLED", out var e) || !String.Equals(e, "false", StringComparison.OrdinalIgnoreCase);
        var port = environment.TryGetValue("FLOCI_SERVICES_DSQL_PORT", out var p) && Int32.TryParse(p, out var number) ? number : Port;
        return enabled && !mock ? new[] { port } : Array.Empty<int>();
    }

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "PORT"] = Port.ToString(CultureInfo.InvariantCulture);
        env[prefix + "ENDPOINT_SUFFIX"] = EndpointSuffix;
        env[prefix + "IMAGE"] = Image;
        if (DockerNetwork is not null)
        {
            env[prefix + "DOCKER_NETWORK"] = DockerNetwork;
        }
    }
}
