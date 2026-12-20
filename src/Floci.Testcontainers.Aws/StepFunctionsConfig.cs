using System.Globalization;
using System.Collections.Generic;
using System.Text;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's Step Functions emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithStepFunctions(StepFunctionsConfig)" />:
/// <code>
/// await using var floci = new FlociBuilder(TestImages.Floci)
///     .WithStepFunctions(new StepFunctionsConfig())
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record StepFunctionsConfig : FlociServiceConfig
{
    /// <summary>Gets allow plaintext http; defaults to <c>true</c>.</summary>
    public bool AllowPlaintextHttp { get; init; } = true;

    /// <summary>Gets mock config file; null preserves the emulator default.</summary>
    public string? MockConfigFile { get; init; }

    /// <summary>Gets max wait seconds; defaults to <c>30</c>.</summary>
    public int MaxWaitSeconds { get; init; } = 30;

    /// <summary>Gets inline mock configuration JSON copied before startup unless an explicit environment destination belongs to the caller.</summary>
    public string? MockConfig { get; init; }

    internal string? ResolvedMockConfigFile => MockConfigFile ?? (MockConfig is null ? null : "/tmp/floci-sfn-mock-config.json");
    internal override string ResourceEnvironmentKey => EnvPrefix + "MOCK_CONFIG_FILE";
    internal override IReadOnlyDictionary<string, byte[]> ResourceMappings => MockConfig is null
        ? new Dictionary<string, byte[]>()
        : new Dictionary<string, byte[]> { [ResolvedMockConfigFile!] = Encoding.UTF8.GetBytes(MockConfig) };

    /// <inheritdoc />
    protected override string ServiceKey => "STEPFUNCTIONS";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "ALLOW_PLAINTEXT_HTTP"] = (AllowPlaintextHttp ? "true" : "false");
        if (ResolvedMockConfigFile is not null) { env[prefix + "MOCK_CONFIG_FILE"] = ResolvedMockConfigFile; }
        env[prefix + "MAX_WAIT_SECONDS"] = MaxWaitSeconds.ToString(CultureInfo.InvariantCulture);

    }
}
