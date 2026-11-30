using JetBrains.Annotations;

namespace Floci.Testcontainers.Core;

/// <summary>
/// The HTTP paths of an emulator's control plane: health, hook-aware readiness, state reset and
/// the TLS certificate.
/// </summary>
/// <param name="Health">GET; answers 200 once the emulator is ready.</param>
/// <param name="Init">
/// GET; reports the startup hooks (<c>completed.ready</c>), or <see langword="null" /> when the
/// image has none and readiness is the health path.
/// </param>
/// <param name="Reset">POST; wipes all emulator state, or <see langword="null" /> when the image has none.</param>
/// <param name="TlsCert">
/// GET; the PEM certificate HTTPS clients must trust, or <see langword="null" /> when the image has
/// no certificate endpoint.
/// </param>
[PublicAPI]
public sealed record ControlPlanePaths(string Health, string? Init, string? Reset, string? TlsCert)
{
    /// <summary>
    /// Gets the contract every current Floci emulator serves, whatever the cloud:
    /// <c>/_floci/health</c>, <c>/_floci/init</c>, <c>/_floci/state/reset</c> and <c>/_floci/tls-cert</c>.
    /// </summary>
    public static ControlPlanePaths Contract { get; } =
        new("/_floci/health", "/_floci/init", "/_floci/state/reset", "/_floci/tls-cert");
}
