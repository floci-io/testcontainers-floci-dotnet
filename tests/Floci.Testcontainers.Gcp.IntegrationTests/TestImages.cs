namespace Floci.Testcontainers.Gcp.Tests;

/// <summary>
/// Shared image references for the integration tests. Centralised so the pinned Floci GCP tag
/// is defined in one place; keep it in sync with <c>.github/docker-images.txt</c>.
/// </summary>
internal static class TestImages
{
    /// <summary>
    /// The image the suite runs on: a release that serves the <c>/_floci</c> control-plane contract.
    /// </summary>
    public const string FlociGcp = "floci/floci-gcp:0.14.0";

    /// <summary>
    /// A release that predates the <c>/_floci</c> contract, for the control-plane fallback tests
    /// (<c>ControlPlaneFallbackTest</c>) only.
    /// </summary>
    public const string FlociGcpPreContract = "floci/floci-gcp:0.11.0";
}
