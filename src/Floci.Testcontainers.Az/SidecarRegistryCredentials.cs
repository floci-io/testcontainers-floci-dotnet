using System;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>Username/password credentials forwarded to a selected sidecar registry.</summary>
[PublicAPI]
public sealed class SidecarRegistryCredentials
{
    /// <summary>Initializes credentials for a sidecar registry.</summary>
    /// <param name="username">Registry username.</param>
    /// <param name="password">Registry password or access token used as a password.</param>
    public SidecarRegistryCredentials(string username, string password)
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Password = password ?? throw new ArgumentNullException(nameof(password));
    }

    /// <summary>Gets the registry username.</summary>
    public string Username { get; }

    /// <summary>Gets the registry password.</summary>
    public string Password { get; }

    /// <inheritdoc />
    public override string ToString() => "SidecarRegistryCredentials (redacted)";
}
