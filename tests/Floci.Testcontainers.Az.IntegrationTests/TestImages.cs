namespace Floci.Testcontainers.Az.Tests;

/// <summary>
/// Shared image references for the integration tests. Centralised so the pinned Floci Azure tag
/// is defined in one place; keep it in sync with <c>.github/docker-images.txt</c>.
/// </summary>
internal static class TestImages
{
    /// <summary>
    /// The image the suite runs on: a release that serves the <c>/_floci</c> control-plane contract.
    /// </summary>
    public const string FlociAz = "floci/floci-az:0.18.0";

    /// <summary>
    /// A release that predates the <c>/_floci</c> contract, for the control-plane fallback tests
    /// (<c>ControlPlaneFallbackTest</c>) only.
    /// </summary>
    public const string FlociAzPreContract = "floci/floci-az:0.15.0";
}
