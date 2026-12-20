using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>Configuration for Floci's IOT service.</summary>
[PublicAPI]
public sealed record IotConfig : FlociServiceConfig
{
    /// <summary>Gets the mqtt enabled setting.</summary>
    public bool MqttEnabled { get; init; } = true;

    /// <summary>Gets the mqtt auto start setting.</summary>
    public bool MqttAutoStart { get; init; } = false;

    /// <summary>Gets the mqtt host setting.</summary>
    public string MqttHost { get; init; } = "0.0.0.0";

    /// <summary>Gets the mqtt port setting.</summary>
    public int MqttPort { get; init; } = 1883;

    /// <summary>Gets the rule sql strict setting.</summary>
    public bool RuleSqlStrict { get; init; } = false;

    /// <summary>Gets the endpoint address setting.</summary>
    public string? EndpointAddress { get; init; }

    /// <summary>Gets the mqtt tls port setting.</summary>
    public int MqttTlsPort { get; init; } = 8883;

    /// <inheritdoc />
    protected override string ServiceKey => "IOT";

    /// <inheritdoc />
    internal override IReadOnlyCollection<int> RandomHostPorts(IReadOnlyDictionary<string, string> environment)
    {
        bool Flag(string key, bool fallback) => environment.TryGetValue(key, out var value) ? String.Equals(value, "true", StringComparison.OrdinalIgnoreCase) : fallback;
        int Port(string key, int fallback) => environment.TryGetValue(key, out var value) && Int32.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var port) ? port : fallback;
        if (!Flag("FLOCI_SERVICES_IOT_ENABLED", Enabled) || !Flag("FLOCI_SERVICES_IOT_MQTT_ENABLED", MqttEnabled)) { return Array.Empty<int>(); }
        var ports = new List<int> { Port("FLOCI_SERVICES_IOT_MQTT_PORT", MqttPort) };
        if (Flag("FLOCI_TLS_ENABLED", false)) { ports.Add(Port("FLOCI_SERVICES_IOT_MQTT_TLS_PORT", MqttTlsPort)); }
        return ports;
    }

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "MQTT_ENABLED"] = MqttEnabled ? "true" : "false";
        env[prefix + "MQTT_AUTO_START"] = MqttAutoStart ? "true" : "false";
        env[prefix + "MQTT_HOST"] = MqttHost;
        env[prefix + "MQTT_PORT"] = MqttPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "RULE_SQL_STRICT"] = RuleSqlStrict ? "true" : "false";
        if (EndpointAddress is not null)
        {
            env[prefix + "ENDPOINT_ADDRESS"] = EndpointAddress;
        }
        env[prefix + "MQTT_TLS_PORT"] = MqttTlsPort.ToString(CultureInfo.InvariantCulture);
    }
}
