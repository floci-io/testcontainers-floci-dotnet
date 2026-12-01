namespace Floci.Testcontainers.Aws.Tests;

/// <summary>
/// Shared image references for the integration tests. Centralised so the pinned Floci tag is
/// defined in one place and tests use the image-parameter constructor (not the obsolete
/// parameterless one).
/// </summary>
internal static class TestImages
{
    /// <summary>
    /// The image the suite runs on: a release that serves the <c>/_floci</c> control-plane contract.
    /// </summary>
    public const string Floci = "floci/floci:2.6.0";

    /// <summary>
    /// A release that predates the <c>/_floci</c> contract, for the control-plane fallback tests
    /// (<c>ControlPlaneFallbackTest</c>) only.
    /// </summary>
    public const string FlociPreContract = "floci/floci:2.3.0";
}
