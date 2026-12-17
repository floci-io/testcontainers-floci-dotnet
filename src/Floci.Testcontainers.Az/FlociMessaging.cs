using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Floci.Testcontainers.Az;

// Namespace metadata reports published ports even when the emulator reaches its broker on a
// container network. Use the Testcontainers host with that port, without Docker name discovery.
internal static class FlociMessaging
{
    private static readonly HttpClient Http = new();

    internal static async Task<string> ConnectionStringAsync(
        string endpoint, string host, string account, string service, string namespaceName,
        CancellationToken ct, HttpClient? http = null)
    {
        if (string.IsNullOrWhiteSpace(namespaceName))
        {
            throw new ArgumentException("A namespace name is required.", nameof(namespaceName));
        }

        var path = endpoint + "/" + Uri.EscapeDataString(account) + "-" + service
            + "/namespaces/" + Uri.EscapeDataString(namespaceName);
        using var response = await (http ?? Http).GetAsync(path, ct).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException("The " + service + " namespace '" + namespaceName
                + "' does not exist, or the service is disabled. Create the namespace before requesting its connection string.");
        }

        response.EnsureSuccessStatusCode();
        using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
        return ConnectionString(json.RootElement, host, service, namespaceName);
    }

    internal static string ConnectionString(JsonElement metadata, string host, string service, string namespaceName)
    {
        if (metadata.TryGetProperty("mocked", out var mocked) && mocked.ValueKind == JsonValueKind.True)
        {
            throw new InvalidOperationException("The " + service + " namespace '" + namespaceName
                + "' is mocked and has no AMQP broker. Set Mocked=false before creating it.");
        }

        if (!metadata.TryGetProperty("amqpHostPort", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var port)
            || port < 1 || port > ushort.MaxValue)
        {
            throw new InvalidOperationException("The " + service + " namespace '" + namespaceName
                + "' has no published AMQP port. Wait for its broker to be ready and use an image that reports amqpHostPort.");
        }

        var endpoint = new UriBuilder("sb", host, port).Uri.GetLeftPart(UriPartial.Authority);
        return "Endpoint=" + endpoint
            + ";SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=devkey;UseDevelopmentEmulator=true;";
    }
}
