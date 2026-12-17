using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Configurations;
using Microsoft.Extensions.Logging;

namespace Floci.Testcontainers.Aws;

// Keep image resolution, authentication and pulling in Testcontainers. Its final create-parameter
// modifier runs after the image is available and after every caller modifier has been applied.
internal sealed class FlociBaseUrlStartup
{
    internal const string ScriptPath = "/tmp/testcontainers-floci-start.sh";
    internal const string ReadyPath = ScriptPath + ".ready";

    private readonly FlociConfiguration _configuration;
    private string[]? _command;
    private bool _tls;

    internal FlociBaseUrlStartup(FlociConfiguration configuration)
    {
        _configuration = configuration;
    }

    internal CancellationToken CreationToken { get; set; }

    internal bool Wrapped => _command is not null;

    internal FlociConfiguration Configure()
    {
        var modifiers = new ResourceConfiguration<CreateContainerParameters>(
            parameterModifiers: new Action<CreateContainerParameters>[] { Prepare });
        var callbacks = new ContainerConfiguration(startupCallback: async (container, configuration, ct) =>
        {
            if (_command is not null)
            {
                var endpoint = new UriBuilder(_tls ? "https" : "http", container.Hostname,
                    container.GetMappedPublicPort(FlociBuilder.FlociPort)).Uri.GetLeftPart(UriPartial.Authority);
                await container.CopyAsync(Encoding.UTF8.GetBytes(StartScript(endpoint, _command)), ScriptPath, ct: ct)
                    .ConfigureAwait(false);
                await container.CopyAsync(Encoding.UTF8.GetBytes("ready\n"), ReadyPath, ct: ct).ConfigureAwait(false);
            }

            // The gate must be released before caller callbacks or readiness can reach the emulator.
            if (_configuration.StartupCallback is not null)
            {
                await _configuration.StartupCallback(container, configuration, ct).ConfigureAwait(false);
            }
        });
        return new FlociConfiguration(
            new FlociConfiguration(_configuration, new FlociConfiguration(modifiers)),
            new FlociConfiguration(callbacks));
    }

    internal void Prepare(CreateContainerParameters parameters)
    {
        _command = null;
        // A reused container can already be running, so it cannot wait for this instance's script.
        // A hostname override can intentionally advertise a container-network alias and its
        // internal port, so keep the family-wide explicit opt-out rather than imposing a host port.
        if (_configuration.Reuse == true || HasEnvironment(parameters.Env, "FLOCI_BASE_URL")
            || HasEnvironment(parameters.Env, "FLOCI_HOSTNAME"))
        {
            return;
        }

        // Automatic startup injection needs a writable directory. Callers using read-only images
        // can supply their advertised endpoint explicitly instead.
        if (parameters.HostConfig?.ReadonlyRootfs == true)
        {
            _configuration.Logger.LogWarning("Skipping automatic FLOCI_BASE_URL for a read-only root filesystem; set FLOCI_BASE_URL explicitly.");
            return;
        }

        var cleared = parameters.Entrypoint?.Count == 1 && parameters.Entrypoint[0] == string.Empty;
        var entrypoint = cleared ? Array.Empty<string>() : parameters.Entrypoint?.ToArray() ?? Array.Empty<string>();
        var command = parameters.Cmd?.ToArray() ?? Array.Empty<string>();
        // Docker distinguishes an omitted entrypoint from an explicitly cleared one. Its empty
        // string sentinel clears the entrypoint and also suppresses image-command inheritance.
        var inheritEntrypoint = parameters.Entrypoint is null;
        var inheritCommand = !cleared && entrypoint.Length == 0 && command.Length == 0;
        if (inheritEntrypoint || inheritCommand)
        {
            using var client = _configuration.DockerEndpointAuthConfig.GetDockerClientBuilder(Guid.NewGuid()).Build();
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(CreationToken);
            timeout.CancelAfter(TimeSpan.FromMinutes(1));
            ImageInspectResponse image;
            try
            {
                image = client.Images.InspectImageAsync(parameters.Image, timeout.Token).GetAwaiter().GetResult();
            }
            catch (DockerApiException exception)
            {
                _configuration.Logger.LogWarning(exception, "Skipping automatic FLOCI_BASE_URL: cannot inspect image {Image}.", parameters.Image);
                return;
            }

            if (inheritEntrypoint)
            {
                entrypoint = image.Config?.Entrypoint?.ToArray() ?? Array.Empty<string>();
            }

            if (inheritCommand)
            {
                command = image.Config?.Cmd?.ToArray() ?? Array.Empty<string>();
            }
        }

        _command = entrypoint.Concat(command).ToArray();
        if (_command.Length == 0)
        {
            _command = null;
            return;
        }

        _tls = parameters.Env?.Any(value => string.Equals(value, "FLOCI_TLS_ENABLED=true", StringComparison.OrdinalIgnoreCase)) == true;
        parameters.Entrypoint = new[] { "/bin/sh" };
        // UnsafeStartContainerAsync resets the gate before each managed start.
        parameters.Cmd = new[] { "-c", "while [ ! -s " + ReadyPath + " ]; do sleep 0.1; done; exec /bin/sh " + ScriptPath };
    }

    internal static bool HasEnvironment(IEnumerable<string>? env, string key) =>
        env?.Any(value => value.StartsWith(key + "=", StringComparison.Ordinal)) == true;

    internal static string StartScript(string endpoint, IEnumerable<string> command) =>
        "#!/bin/sh\nexport FLOCI_BASE_URL=" + Quote(endpoint) + "\nexec " + string.Join(" ", command.Select(Quote)) + "\n";

    private static string Quote(string value) => "'" + value.Replace("'", "'\"'\"'") + "'";
}
