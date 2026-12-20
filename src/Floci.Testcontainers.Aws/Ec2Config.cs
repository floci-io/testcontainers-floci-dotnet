using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's EC2 emulation.
/// </summary>
/// <remarks>
/// In real mode (the default) EC2 instances are backed by Docker containers, so the Docker socket
/// is mounted; in mock mode instances go straight to RUNNING with no container. The IMDS
/// (instance metadata) port is published to the host.
/// </remarks>
[PublicAPI]
public sealed record Ec2Config : FlociServiceConfig
{
    /// <summary>
    /// Gets a value indicating whether instances go straight to RUNNING without launching Docker
    /// containers. Defaults to <see langword="false" />.
    /// </summary>
    public bool Mock { get; init; }

    /// <summary>
    /// Gets the host port for the IMDS (instance metadata) HTTP server. Defaults to <c>9169</c>.
    /// </summary>
    public int ImdsPort { get; init; } = 9169;

    /// <summary>
    /// Gets the lowest host port published for instance SSH access. Defaults to <c>2200</c>.
    /// </summary>
    public int SshPortRangeStart { get; init; } = 2200;

    /// <summary>
    /// Gets the highest host port published for instance SSH access. Defaults to <c>2299</c>.
    /// </summary>
    public int SshPortRangeEnd { get; init; } = 2299;

    /// <summary>Gets publish security group ports; null preserves the emulator default.</summary>
    public bool? PublishSecurityGroupPorts { get; init; }

    /// <summary>Gets app port range start; null preserves the emulator default.</summary>
    public int? AppPortRangeStart { get; init; }

    /// <summary>Gets max published ports per instance; null preserves the emulator default.</summary>
    public int? MaxPublishedPortsPerInstance { get; init; }

    /// <summary>Gets socat image; null preserves the emulator default.</summary>
    public string? SocatImage { get; init; }

    /// <summary>Gets aws faithful private ip; null preserves the emulator default.</summary>
    public bool? AwsFaithfulPrivateIp { get; init; }

    /// <summary>Gets container ips routable; null preserves the emulator default.</summary>
    public bool? ContainerIpsRoutable { get; init; }

    /// <summary>Gets image catalog file; null preserves the emulator default.</summary>
    public string? ImageCatalogFile { get; init; }

    /// <summary>Gets reconcile containers on startup; null preserves the emulator default.</summary>
    public bool? ReconcileContainersOnStartup { get; init; }

    /// <summary>Gets volume block devices; null preserves the emulator default.</summary>
    public bool? VolumeBlockDevices { get; init; }

    /// <summary>Gets volume helper image; null preserves the emulator default.</summary>
    public string? VolumeHelperImage { get; init; }

    /// <summary>Gets instance resource limits; null preserves the emulator default.</summary>
    public bool? InstanceResourceLimits { get; init; }

    /// <summary>Gets vpc networks enabled; null preserves the emulator default.</summary>
    public bool? VpcNetworksEnabled { get; init; }

    /// <summary>Gets vpc networks fallback pool; null preserves the emulator default.</summary>
    public string? VpcNetworksFallbackPool { get; init; }

    /// <summary>Gets vpc networks fallback prefix length; null preserves the emulator default.</summary>
    public int? VpcNetworksFallbackPrefixLength { get; init; }

    /// <summary>Gets vpc networks reconcile on startup; null preserves the emulator default.</summary>
    public bool? VpcNetworksReconcileOnStartup { get; init; }

    /// <summary>Gets vpc networks driver; null preserves the emulator default.</summary>
    public string? VpcNetworksDriver { get; init; }

    /// <summary>Gets managed prefix list catalog path; null preserves the emulator default.</summary>
    public string? ManagedPrefixListCatalogPath { get; init; }

    /// <summary>Gets enforce vcpu quotas; null preserves the emulator default.</summary>
    public bool? EnforceVcpuQuotas { get; init; }

    /// <summary>Gets public ip from service network; null preserves the emulator default.</summary>
    public bool? PublicIpFromServiceNetwork { get; init; }

    /// <summary>Gets mock public address; null preserves the emulator default.</summary>
    public string? MockPublicAddress { get; init; }

    /// <summary>Gets the optional number of published application ports. Null preserves the emulator range and creates no additional host bindings.</summary>
    public int? AppPortsCount { get; init; }

    /// <summary>Gets automatic public address behavior for mock instances; null preserves the emulator default.</summary>
    public Ec2MockPublicAddresses? MockPublicAddresses { get; init; }

    /// <summary>Gets inline image catalog YAML copied before startup, unless an explicit environment destination belongs to the caller.</summary>
    public string? ImageCatalog { get; init; }

    internal string? ResolvedImageCatalogPath => ImageCatalogFile ?? (ImageCatalog is null ? null : "/tmp/floci-ec2-image-catalog.yaml");

    internal override string ResourceEnvironmentKey => EnvPrefix + "IMAGE_CATALOG_PATH";
    internal override IReadOnlyDictionary<string, byte[]> ResourceMappings => ImageCatalog is null
        ? new Dictionary<string, byte[]>()
        : new Dictionary<string, byte[]> { [ResolvedImageCatalogPath!] = Encoding.UTF8.GetBytes(ImageCatalog) };

    internal override IReadOnlyCollection<int> EffectiveFixedHostPorts(IReadOnlyDictionary<string, string> environment)
    {
        var ports = new List<int> { ReadPort(environment, "IMDS_PORT", Enabled ? ImdsPort : 9169) };
        var explicitRange = (Enabled && (AppPortRangeStart is not null || AppPortsCount is not null))
            || environment.ContainsKey(EnvPrefix + "APP_PORT_RANGE_START") || environment.ContainsKey(EnvPrefix + "APP_PORT_RANGE_END");
        if (explicitRange && Flag(environment, "PUBLISH_SECURITY_GROUP_PORTS", Enabled ? PublishSecurityGroupPorts ?? true : true))
        {
            var first = ReadPort(environment, "APP_PORT_RANGE_START", Enabled ? AppPortRangeStart ?? 30000 : 30000);
            var last = environment.ContainsKey(EnvPrefix + "APP_PORT_RANGE_END")
            ? ReadPort(environment, "APP_PORT_RANGE_END", 1) : PortRange.Maximum(first, Enabled ? AppPortsCount ?? 10 : 10);
            ports.AddRange(PortRange.Ports(first, last - first + 1));
        }
        return ports.Distinct().ToArray();
    }

    /// <inheritdoc />
    protected override string ServiceKey => "EC2";

    /// <inheritdoc />
    internal override bool RequiresDockerAccess => !Mock;

    /// <inheritdoc />
    internal override IReadOnlyCollection<int> FixedHostPorts => new[] { ImdsPort };

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        if (PublishSecurityGroupPorts is not null) { env[prefix + "PUBLISH_SECURITY_GROUP_PORTS"] = (PublishSecurityGroupPorts.Value ? "true" : "false"); }
        if (AppPortRangeStart is not null) { env[prefix + "APP_PORT_RANGE_START"] = AppPortRangeStart.Value.ToString(CultureInfo.InvariantCulture); }
        if (MaxPublishedPortsPerInstance is not null) { env[prefix + "MAX_PUBLISHED_PORTS_PER_INSTANCE"] = MaxPublishedPortsPerInstance.Value.ToString(CultureInfo.InvariantCulture); }
        if (SocatImage is not null) { env[prefix + "SOCAT_IMAGE"] = SocatImage; }
        if (AwsFaithfulPrivateIp is not null) { env[prefix + "AWS_FAITHFUL_PRIVATE_IP"] = (AwsFaithfulPrivateIp.Value ? "true" : "false"); }
        if (ContainerIpsRoutable is not null) { env[prefix + "CONTAINER_IPS_ROUTABLE"] = (ContainerIpsRoutable.Value ? "true" : "false"); }
        if (ResolvedImageCatalogPath is not null) { env[prefix + "IMAGE_CATALOG_PATH"] = ResolvedImageCatalogPath; }
        if (ReconcileContainersOnStartup is not null) { env[prefix + "RECONCILE_CONTAINERS_ON_STARTUP"] = (ReconcileContainersOnStartup.Value ? "true" : "false"); }
        if (VolumeBlockDevices is not null) { env[prefix + "VOLUME_BLOCK_DEVICES"] = (VolumeBlockDevices.Value ? "true" : "false"); }
        if (VolumeHelperImage is not null) { env[prefix + "VOLUME_HELPER_IMAGE"] = VolumeHelperImage; }
        if (InstanceResourceLimits is not null) { env[prefix + "INSTANCE_RESOURCE_LIMITS"] = (InstanceResourceLimits.Value ? "true" : "false"); }
        if (VpcNetworksEnabled is not null) { env[prefix + "VPC_NETWORKS_ENABLED"] = (VpcNetworksEnabled.Value ? "true" : "false"); }
        if (VpcNetworksFallbackPool is not null) { env[prefix + "VPC_NETWORKS_FALLBACK_POOL"] = VpcNetworksFallbackPool; }
        if (VpcNetworksFallbackPrefixLength is not null) { env[prefix + "VPC_NETWORKS_FALLBACK_PREFIX_LENGTH"] = VpcNetworksFallbackPrefixLength.Value.ToString(CultureInfo.InvariantCulture); }
        if (VpcNetworksReconcileOnStartup is not null) { env[prefix + "VPC_NETWORKS_RECONCILE_ON_STARTUP"] = (VpcNetworksReconcileOnStartup.Value ? "true" : "false"); }
        if (VpcNetworksDriver is not null) { env[prefix + "VPC_NETWORKS_DRIVER"] = VpcNetworksDriver; }
        if (ManagedPrefixListCatalogPath is not null) { env[prefix + "MANAGED_PREFIX_LIST_CATALOG_PATH"] = ManagedPrefixListCatalogPath; }
        if (EnforceVcpuQuotas is not null) { env[prefix + "ENFORCE_VCPU_QUOTAS"] = (EnforceVcpuQuotas.Value ? "true" : "false"); }
        if (PublicIpFromServiceNetwork is not null) { env[prefix + "PUBLIC_IP_FROM_SERVICE_NETWORK"] = (PublicIpFromServiceNetwork.Value ? "true" : "false"); }
        if (MockPublicAddress is not null) { env[prefix + "MOCK_PUBLIC_ADDRESS"] = MockPublicAddress; }
        if (AppPortRangeStart is not null || AppPortsCount is not null)
        {
            var first = AppPortRangeStart ?? 30000;
            env[prefix + "APP_PORT_RANGE_START"] = first.ToString(CultureInfo.InvariantCulture);
            env[prefix + "APP_PORT_RANGE_END"] = PortRange.Maximum(first, AppPortsCount ?? 10).ToString(CultureInfo.InvariantCulture);
        }
        if (MockPublicAddresses is not null) { env[prefix + "MOCK_PUBLIC_ADDRESSES"] = MockPublicAddresses.Value.ToString().ToLowerInvariant(); }
        // Auto Scaling is a separate Floci service (FLOCI_SERVICES_AUTOSCALING_*), enabled by
        // default and configured via AutoScalingConfig / WithAutoScaling — not coupled to EC2.
        env[prefix + "MOCK"] = Mock ? "true" : "false";
        env[prefix + "IMDS_PORT"] = ImdsPort.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SSH_PORT_RANGE_START"] = SshPortRangeStart.ToString(CultureInfo.InvariantCulture);
        env[prefix + "SSH_PORT_RANGE_END"] = SshPortRangeEnd.ToString(CultureInfo.InvariantCulture);
    }
}

/// <summary>Automatic public IPv4 address policy for mock EC2 instances.</summary>
public enum Ec2MockPublicAddresses
{
    /// <summary>No automatic public address.</summary>
    None,
    /// <summary>Use the reserved documentation address range.</summary>
    Documentation,
    /// <summary>Use the explicitly configured mock public address.</summary>
    Fixed
}
