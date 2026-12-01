namespace Floci.Testcontainers.Oci.Tests;

/// <summary>
/// Shared image references for the integration tests. Centralised so the pinned Floci OCI tag
/// is defined in one place; keep it in sync with <c>.github/docker-images.txt</c>.
/// </summary>
internal static class TestImages
{
    /// <summary>
    /// The image the suite runs on: a release that serves the <c>/_floci</c> control-plane contract.
    /// </summary>
    public const string FlociOci = "floci/floci-oci:0.7.0";

    /// <summary>
    /// A release that predates the <c>/_floci</c> contract, for the control-plane fallback tests
    /// (<c>ControlPlaneFallbackTest</c>) only.
    /// </summary>
    public const string FlociOciPreContract = "floci/floci-oci:0.5.0";
}
