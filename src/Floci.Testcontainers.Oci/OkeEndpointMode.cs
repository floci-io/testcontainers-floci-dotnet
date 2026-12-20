namespace Floci.Testcontainers.Oci;

/// <summary>The endpoints advertised in kubeconfig files.</summary>
public enum OkeEndpointMode
{
    /// <summary>Use host.</summary>
    Host,
    /// <summary>Use network.</summary>
    Network,
}
