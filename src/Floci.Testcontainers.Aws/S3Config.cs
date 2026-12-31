using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's S3 emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithS3(S3Config)" />:
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithS3(new S3Config { PresignExpirySeconds = 7200 })
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record S3Config : FlociServiceConfig
{
    /// <summary>
    /// Gets the default presign expiry in seconds. Defaults to <c>3600</c>.
    /// </summary>
    public int PresignExpirySeconds { get; init; } = 3600;

    /// <summary>
    /// Gets a value indicating whether a SigV4 request signed for a Region other than its bucket's
    /// is answered with S3's <c>301 PermanentRedirect</c> and the bucket's Region in
    /// <c>x-amz-bucket-region</c>. Defaults to <see langword="true" />.
    /// </summary>
    public bool RegionRedirect { get; init; } = true;

    /// <inheritdoc />
    protected override string ServiceKey => "S3";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "DEFAULT_PRESIGN_EXPIRY_SECONDS"] = PresignExpirySeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "REGION_REDIRECT"] = RegionRedirect ? "true" : "false";
    }
}
