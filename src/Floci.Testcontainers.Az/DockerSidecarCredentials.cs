using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Floci.Testcontainers.Az;

// Docker's credential-helper protocol is public. Do not reflect into Testcontainers' internal
// registry provider or log its configuration, helper output or resolved credential values.
internal static class DockerSidecarCredentials
{
    internal static SidecarRegistryCredentials? Resolve(string registry)
    {
        var directory = Environment.GetEnvironmentVariable("DOCKER_CONFIG");
        if (string.IsNullOrEmpty(directory))
        {
            directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".docker");
        }

        var path = Path.Combine(directory, "config.json");
        if (File.Exists(path))
        {
            using var config = Parse(File.ReadAllText(path));
            var credential = FromConfig(config.RootElement, registry, ReadHelper);
            if (credential is not null)
            {
                return credential;
            }
        }

        var auth = Environment.GetEnvironmentVariable("DOCKER_AUTH_CONFIG");
        if (string.IsNullOrWhiteSpace(auth))
        {
            return null;
        }

        using var fallback = Parse(auth!);
        return FromConfig(fallback.RootElement, registry, (_, _) => null);
    }

    internal static SidecarRegistryCredentials? FromConfig(
        JsonElement config, string registry, Func<string, string, SidecarRegistryCredentials?> helper)
    {
        var normalized = Normalize(registry);
        // Docker stores Hub logins under this historical key, regardless of image alias.
        var helperKey = normalized == "docker.io" ? "https://index.docker.io/v1/" : normalized;
        if (config.TryGetProperty("credHelpers", out var helpers))
        {
            foreach (var entry in helpers.EnumerateObject())
            {
                if (Normalize(entry.Name) == normalized && entry.Value.GetString() is { } name)
                {
                    var credential = helper(name, helperKey);
                    if (credential is not null)
                    {
                        return credential;
                    }
                }
            }
        }

        if (config.TryGetProperty("credsStore", out var store) && store.GetString() is { } storeName)
        {
            var credential = helper(storeName, helperKey);
            if (credential is not null)
            {
                return credential;
            }
        }

        if (!config.TryGetProperty("auths", out var auths))
        {
            return null;
        }

        foreach (var entry in auths.EnumerateObject())
        {
            if (Normalize(entry.Name) != normalized)
            {
                continue;
            }

            if (entry.Value.TryGetProperty("identitytoken", out var token) && !string.IsNullOrEmpty(token.GetString()))
            {
                throw new InvalidOperationException("The sidecar registry uses identity-token credentials, which the emulator cannot forward. Supply a username/password credential resolver.");
            }

            if (entry.Value.TryGetProperty("auth", out var auth) && auth.GetString() is { } encoded)
            {
                try
                {
                    var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
                    var separator = decoded.IndexOf(':');
                    if (separator >= 0)
                    {
                        return new SidecarRegistryCredentials(decoded.Substring(0, separator), decoded.Substring(separator + 1));
                    }
                }
                catch (FormatException)
                {
                    // Do not include the secret-bearing value in the exception.
                }

                throw new InvalidOperationException("Invalid Docker sidecar registry credentials.");
            }
        }

        return null;
    }

    internal static string Normalize(string registry)
    {
        var address = registry.Contains("://") ? registry : "https://" + registry;
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri))
        {
            return registry.TrimEnd('/').ToLowerInvariant();
        }

        var host = uri.Authority.ToLowerInvariant();
        return host == "index.docker.io" || host == "registry-1.docker.io" ? "docker.io" : host;
    }

    private static JsonDocument Parse(string json)
    {
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("Invalid Docker registry credential configuration.");
        }
    }

    private static SidecarRegistryCredentials? ReadHelper(string helper, string registry)
    {
        if (string.IsNullOrEmpty(helper) || helper.Any(ch => !char.IsLetterOrDigit(ch) && ch != '-' && ch != '_' && ch != '.'))
        {
            throw new InvalidOperationException("Invalid Docker credential-helper name.");
        }

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo("docker-credential-" + helper, "get")
            {
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            },
        };
        try
        {
            process.Start();
        }
        catch (Win32Exception)
        {
            // A copied Docker configuration can name a helper absent on this host. Like Docker's
            // other credential sources, the file auths and environment fallback can still work.
            return null;
        }

        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        process.StandardInput.WriteLine(registry);
        process.StandardInput.Close();
        if (!process.WaitForExit(30000) || !Task.WhenAll(output, errors).Wait(1000))
        {
            if (!process.HasExited)
            {
                process.Kill();
            }
            throw new TimeoutException("The Docker credential helper did not finish within 30 seconds.");
        }

        _ = errors.GetAwaiter().GetResult();
        var json = output.GetAwaiter().GetResult();
        if (process.ExitCode != 0)
        {
            return null;
        }

        using var response = Parse(json);
        var root = response.RootElement;
        if (!root.TryGetProperty("Username", out var user) || !root.TryGetProperty("Secret", out var secret)
            || user.GetString() is not { } username || secret.GetString() is not { } password)
        {
            throw new InvalidOperationException("The Docker credential helper returned an invalid credential response.");
        }

        if (username == "<token>")
        {
            throw new InvalidOperationException("The Docker credential helper returned an identity token. Supply a username/password sidecar credential resolver.");
        }

        return new SidecarRegistryCredentials(username, password);
    }
}
