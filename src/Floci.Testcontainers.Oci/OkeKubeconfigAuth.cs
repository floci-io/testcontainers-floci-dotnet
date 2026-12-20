namespace Floci.Testcontainers.Oci;

/// <summary>The authentication in generated kubeconfig files.</summary>
public enum OkeKubeconfigAuth
{
    /// <summary>Use exec.</summary>
    Exec,
    /// <summary>Use token.</summary>
    Token,
}
