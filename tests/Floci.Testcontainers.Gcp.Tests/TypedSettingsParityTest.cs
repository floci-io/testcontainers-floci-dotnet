using System;
using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Gcp.Tests;

public sealed class TypedSettingsParityTest
{
    public static IEnumerable<object[]> Settings() => new object[][]
    {
        new object[] { new BigQueryConfig(), "UploadSessionIdleTimeoutSeconds", 37L, "UPLOAD_SESSION_IDLE_TIMEOUT_SECONDS", "37" },
        new object[] { new BigQueryConfig(), "UploadSessionSweepIntervalSeconds", 37L, "UPLOAD_SESSION_SWEEP_INTERVAL_SECONDS", "37" },
        new object[] { new BigQueryConfig(), "DuckUrl", "custom-value", "DUCK_URL", "custom-value" },
        new object[] { new BigQueryConfig(), "DuckCallbackUrl", "custom-value", "DUCK_CALLBACK_URL", "custom-value" },
        new object[] { new BigQueryConfig(), "DuckDefaultImage", "custom-value", "DUCK_DEFAULT_IMAGE", "custom-value" },
        new object[] { new CloudRunConfig(), "DefaultPort", 37, "EXECUTION_DEFAULT_PORT", "37" },
        new object[] { new CloudRunConfig(), "StartupTimeout", TimeSpan.FromMilliseconds(1750), "EXECUTION_STARTUP_TIMEOUT", "1750ms" },
        new object[] { new CloudRunConfig(), "RequestTimeout", TimeSpan.FromMilliseconds(1750), "EXECUTION_REQUEST_TIMEOUT", "1750ms" },
        new object[] { new CloudRunConfig(), "OperationTimeout", TimeSpan.FromMilliseconds(1750), "EXECUTION_OPERATION_TIMEOUT", "1750ms" },
        new object[] { new CloudRunConfig(), "CleanupTimeout", TimeSpan.FromMilliseconds(1750), "EXECUTION_CLEANUP_TIMEOUT", "1750ms" },
        new object[] { new CloudRunConfig(), "UrlHostSuffix", "custom-value", "EXECUTION_URL_HOST_SUFFIX", "custom-value" },
        new object[] { new CloudRunConfig(), "MaxWorkerInstances", 37, "EXECUTION_MAX_WORKER_INSTANCES", "37" },
        new object[] { new CloudRunConfig(), "SecurityOpts", new[] { "one", "two" }, "EXECUTION_SECURITY_OPTS", "one,two" },
        new object[] { new CloudSqlConfig(), "Postgres15Image", "custom-value", "POSTGRES15_IMAGE", "custom-value" },
        new object[] { new CloudSqlConfig(), "Postgres16Image", "custom-value", "POSTGRES16_IMAGE", "custom-value" },
        new object[] { new CloudSqlConfig(), "Postgres17Image", "custom-value", "POSTGRES17_IMAGE", "custom-value" },
        new object[] { new CloudSqlConfig(), "Postgres18Image", "custom-value", "POSTGRES18_IMAGE", "custom-value" },
        new object[] { new CloudSqlConfig(), "Mysql80Image", "custom-value", "MYSQL80_IMAGE", "custom-value" },
        new object[] { new CloudSqlConfig(), "Mysql84Image", "custom-value", "MYSQL84_IMAGE", "custom-value" },
        new object[] { new CloudSqlConfig(), "StartupTimeoutSeconds", 37, "STARTUP_TIMEOUT_SECONDS", "37" },
        new object[] { new ComputeConfig(), "OperationDelayMs", 37L, "OPERATION_DELAY_MS", "37" },
        new object[] { new ComputeConfig(), "Regions", new[] { "one", "two" }, "REGIONS", "one,two" },
        new object[] { new ComputeConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
        new object[] { new ComputeConfig(), "DockerNetwork", "custom-value", "DOCKER_NETWORK", "custom-value" },
        new object[] { new ComputeConfig(), "InstanceResourceLimits", !new ComputeConfig().InstanceResourceLimits, "INSTANCE_RESOURCE_LIMITS", !new ComputeConfig().InstanceResourceLimits ? "true" : "false" },
        new object[] { new ComputeConfig(), "AllowPrivilegedContainers", !new ComputeConfig().AllowPrivilegedContainers, "ALLOW_PRIVILEGED_CONTAINERS", !new ComputeConfig().AllowPrivilegedContainers ? "true" : "false" },
        new object[] { new ComputeConfig(), "ReconcileContainersOnStartup", !new ComputeConfig().ReconcileContainersOnStartup, "RECONCILE_CONTAINERS_ON_STARTUP", !new ComputeConfig().ReconcileContainersOnStartup ? "true" : "false" },
        new object[] { new ComputeConfig(), "LaunchTimeout", TimeSpan.FromMilliseconds(1750), "LAUNCH_TIMEOUT", "1750ms" },
        new object[] { new ComputeConfig(), "StartupScriptTimeout", TimeSpan.FromMilliseconds(1750), "STARTUP_SCRIPT_TIMEOUT", "1750ms" },
        new object[] { new ComputeConfig(), "ShutdownScriptTimeout", TimeSpan.FromMilliseconds(1750), "SHUTDOWN_SCRIPT_TIMEOUT", "1750ms" },
        new object[] { new ComputeConfig(), "MetadataServerEnabled", !new ComputeConfig().MetadataServerEnabled, "METADATA_SERVER_ENABLED", !new ComputeConfig().MetadataServerEnabled ? "true" : "false" },
        new object[] { new ComputeConfig(), "MetadataServerDefaultWaitTimeout", TimeSpan.FromMilliseconds(1750), "METADATA_SERVER_DEFAULT_WAIT_TIMEOUT", "1750ms" },
        new object[] { new GcpIamConfig(), "BootstrapAdminMember", "custom-value", "BOOTSTRAP_ADMIN_MEMBER", "custom-value" },
        new object[] { new GcpSchedulerConfig(), "InvocationEnabled", !new GcpSchedulerConfig().InvocationEnabled, "INVOCATION_ENABLED", !new GcpSchedulerConfig().InvocationEnabled ? "true" : "false" },
        new object[] { new GcpSchedulerConfig(), "TickIntervalSeconds", 37L, "TICK_INTERVAL_SECONDS", "37" },
        new object[] { new GcsConfig(), "UploadSessionIdleTimeoutSeconds", 37L, "UPLOAD_SESSION_IDLE_TIMEOUT_SECONDS", "37" },
        new object[] { new GcsConfig(), "UploadSessionSweepIntervalSeconds", 37L, "UPLOAD_SESSION_SWEEP_INTERVAL_SECONDS", "37" },
        new object[] { new GcsConfig(), "SoftDeleteSweepIntervalSeconds", 37L, "SOFT_DELETE_SWEEP_INTERVAL_SECONDS", "37" },
        new object[] { new GkeConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
        new object[] { new GkeConfig(), "ApiServerBasePort", 37, "API_SERVER_BASE_PORT", "37" },
        new object[] { new GkeConfig(), "KeepRunningOnShutdown", !new GkeConfig().KeepRunningOnShutdown, "KEEP_RUNNING_ON_SHUTDOWN", !new GkeConfig().KeepRunningOnShutdown ? "true" : "false" },
        new object[] { new GkeConfig(), "EndpointMode", "custom-value", "ENDPOINT_MODE", "custom-value" },
        new object[] { new GkeConfig(), "DockerNetwork", "custom-value", "DOCKER_NETWORK", "custom-value" },
        new object[] { new KafkaConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
        new object[] { new KafkaConfig(), "ConnectImage", "custom-value", "CONNECT_IMAGE", "custom-value" },
        new object[] { new KafkaConfig(), "DockerNetwork", "custom-value", "DOCKER_NETWORK", "custom-value" },
        new object[] { new ServiceUsageConfig(), "EnforcementEnabled", !new ServiceUsageConfig().EnforcementEnabled, "ENFORCEMENT_ENABLED", !new ServiceUsageConfig().EnforcementEnabled ? "true" : "false" },
        new object[] { new ServiceUsageConfig(), "DefaultEnabled", new[] { "one", "two" }, "DEFAULT_ENABLED", "one,two" },
    };

    [Theory]
    [MemberData(nameof(Settings))]
    public void NonDefaultPropertyFlowsThroughPublicBuilderAndReplacementRemovesIt(FlociServiceConfig config, string property, object value, string setting, string expected)
    {
        config.GetType().GetProperty(property)!.SetValue(config, value);
        var name = config.GetType().Name.Replace("Config", "");
        if (name.StartsWith("Gcp", StringComparison.Ordinal)) { name = name.Substring("Gcp".Length); }
        var method = typeof(FlociGcpBuilder).GetMethod("With" + name, new[] { config.GetType() })!;
        var builder = (FlociGcpBuilder)method.Invoke(new FlociGcpBuilder("floci/floci-gcp:latest"), new object[] { config })!;
        var key = config.EnvPrefix + setting;
        Assert.Equal(expected, builder.Environments[key]);
        var disabled = config with { Enabled = false };
        var replaced = (FlociGcpBuilder)method.Invoke(builder, new object[] { disabled })!;
        Assert.DoesNotContain(key, replaced.Environments.Keys);
        var explicitValue = builder.WithEnvironment(key, "caller");
        Assert.Equal("caller", explicitValue.Environments[key]);
    }
}
