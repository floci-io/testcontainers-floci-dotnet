using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Az;

/// <summary>
/// Configuration for Floci's Azure SignalR Service emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociAzBuilder.WithSignalR(SignalRConfig)" />.
/// </remarks>
[PublicAPI]
public sealed record SignalRConfig : AzServiceConfig
{
    /// <summary>Gets the access key setting.</summary>
    public string AccessKey { get; init; } = "bG9jYWwtc2lnbmFsci1kZXZlbG9wbWVudC1rZXk=";

    /// <inheritdoc />
    protected override string ServiceKey => "SIGNALR";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "ACCESS_KEY"] = AccessKey;
    }
}
