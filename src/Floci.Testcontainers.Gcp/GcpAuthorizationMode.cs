namespace Floci.Testcontainers.Gcp;

/// <summary>Whether the emulator enforces stored IAM policies.</summary>
public enum GcpAuthorizationMode
{
    /// <summary>Store policies without enforcing them.</summary>
    Disabled,
    /// <summary>Enforce IAM policies on supported incoming requests.</summary>
    Enforce,
}
