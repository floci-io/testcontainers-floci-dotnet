using System.Collections.Generic;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class ExistingAwsPropertiesTest
{
    [Fact]
    public void Ec2NondefaultPropertiesReachThePublicBuilderAndAreGatedWhenDisabled()
    {
        var config = new Ec2Config
        {
            PublishSecurityGroupPorts = false,
            AppPortRangeStart = 31000,
            MaxPublishedPortsPerInstance = 17,
            SocatImage = "example-value",
            AwsFaithfulPrivateIp = true,
            ContainerIpsRoutable = true,
            ImageCatalogFile = "/catalog.yaml",
            ReconcileContainersOnStartup = false,
            VolumeBlockDevices = false,
            VolumeHelperImage = "example-value",
            InstanceResourceLimits = false,
            VpcNetworksEnabled = false,
            VpcNetworksFallbackPool = "example-value",
            VpcNetworksFallbackPrefixLength = 17,
            VpcNetworksReconcileOnStartup = false,
            VpcNetworksDriver = "example-value",
            ManagedPrefixListCatalogPath = "example-value",
            EnforceVcpuQuotas = true,
            PublicIpFromServiceNetwork = true,
            MockPublicAddress = "example-value",
            AppPortsCount = 3,
            MockPublicAddresses = Ec2MockPublicAddresses.Documentation,
        };
        var builder = new FlociBuilder("floci/floci:latest").WithEc2(config);
        var expected = new Dictionary<string, string>
        {
            ["FLOCI_SERVICES_EC2_PUBLISH_SECURITY_GROUP_PORTS"] = "false",
            ["FLOCI_SERVICES_EC2_APP_PORT_RANGE_START"] = "31000",
            ["FLOCI_SERVICES_EC2_MAX_PUBLISHED_PORTS_PER_INSTANCE"] = "17",
            ["FLOCI_SERVICES_EC2_SOCAT_IMAGE"] = "example-value",
            ["FLOCI_SERVICES_EC2_AWS_FAITHFUL_PRIVATE_IP"] = "true",
            ["FLOCI_SERVICES_EC2_CONTAINER_IPS_ROUTABLE"] = "true",
            ["FLOCI_SERVICES_EC2_IMAGE_CATALOG_PATH"] = "/catalog.yaml",
            ["FLOCI_SERVICES_EC2_RECONCILE_CONTAINERS_ON_STARTUP"] = "false",
            ["FLOCI_SERVICES_EC2_VOLUME_BLOCK_DEVICES"] = "false",
            ["FLOCI_SERVICES_EC2_VOLUME_HELPER_IMAGE"] = "example-value",
            ["FLOCI_SERVICES_EC2_INSTANCE_RESOURCE_LIMITS"] = "false",
            ["FLOCI_SERVICES_EC2_VPC_NETWORKS_ENABLED"] = "false",
            ["FLOCI_SERVICES_EC2_VPC_NETWORKS_FALLBACK_POOL"] = "example-value",
            ["FLOCI_SERVICES_EC2_VPC_NETWORKS_FALLBACK_PREFIX_LENGTH"] = "17",
            ["FLOCI_SERVICES_EC2_VPC_NETWORKS_RECONCILE_ON_STARTUP"] = "false",
            ["FLOCI_SERVICES_EC2_VPC_NETWORKS_DRIVER"] = "example-value",
            ["FLOCI_SERVICES_EC2_MANAGED_PREFIX_LIST_CATALOG_PATH"] = "example-value",
            ["FLOCI_SERVICES_EC2_ENFORCE_VCPU_QUOTAS"] = "true",
            ["FLOCI_SERVICES_EC2_PUBLIC_IP_FROM_SERVICE_NETWORK"] = "true",
            ["FLOCI_SERVICES_EC2_MOCK_PUBLIC_ADDRESS"] = "example-value",
            ["FLOCI_SERVICES_EC2_APP_PORT_RANGE_END"] = "31002",
            ["FLOCI_SERVICES_EC2_MOCK_PUBLIC_ADDRESSES"] = "documentation",
        };
        foreach (var pair in expected) { Assert.Equal(pair.Value, builder.Environments[pair.Key]); }
        var disabled = builder.WithEc2(config with { Enabled = false });
        foreach (var pair in expected) { Assert.DoesNotContain(pair.Key, disabled.Environments.Keys); }
        Assert.Single((config with { Enabled = false }).BuildEnvironment());
    }

    [Fact]
    public void LambdaNondefaultPropertiesReachThePublicBuilderAndAreGatedWhenDisabled()
    {
        var config = new LambdaConfig
        {
            DurableSweepEnabled = false,
            DurableSweepIntervalSeconds = 17,
            ExtraHosts = new[] { "first", "second" },
            EcrBaseUri = "example-value",
            ContainerNamePrefix = "example-value",
            CodeVolumePopulateConcurrency = 17,
            ZipMaxEntries = 17,
            AsyncRetryDelaySeconds = 17,
            HonourArchitectures = true,
            WarmPoolMaxPerFunction = 17,
            WarmPoolMaxTotal = 17,
            DockerFlags = "example-value",
            AcceptExternalLayerArns = true,
            ReconcileContainersOnStartup = false,
            InitTimeoutSeconds = 17,
            ContainerDrainTimeoutSeconds = 17,
            ReactiveS3SyncEnabled = false,
            ReactiveS3SyncAsync = true,
            RuntimeImages = new Dictionary<string, string> { ["python3.12"] = "mirror/python:custom", ["java21.al2023.arm64"] = "mirror/java:custom" },
        };
        var builder = new FlociBuilder("floci/floci:latest").WithLambda(config);
        var expected = new Dictionary<string, string>
        {
            ["FLOCI_SERVICES_LAMBDA_DURABLE_SWEEP_ENABLED"] = "false",
            ["FLOCI_SERVICES_LAMBDA_DURABLE_SWEEP_INTERVAL_SECONDS"] = "17",
            ["FLOCI_SERVICES_LAMBDA_EXTRA_HOSTS"] = "first,second",
            ["FLOCI_SERVICES_LAMBDA_ECR_BASE_URI"] = "example-value",
            ["FLOCI_SERVICES_LAMBDA_CONTAINER_NAME_PREFIX"] = "example-value",
            ["FLOCI_SERVICES_LAMBDA_CODE_VOLUME_POPULATE_CONCURRENCY"] = "17",
            ["FLOCI_SERVICES_LAMBDA_ZIP_MAX_ENTRIES"] = "17",
            ["FLOCI_SERVICES_LAMBDA_ASYNC_RETRY_DELAY_SECONDS"] = "17",
            ["FLOCI_SERVICES_LAMBDA_HONOUR_ARCHITECTURES"] = "true",
            ["FLOCI_SERVICES_LAMBDA_WARM_POOL_MAX_PER_FUNCTION"] = "17",
            ["FLOCI_SERVICES_LAMBDA_WARM_POOL_MAX_TOTAL"] = "17",
            ["FLOCI_SERVICES_LAMBDA_DOCKER_FLAGS"] = "example-value",
            ["FLOCI_SERVICES_LAMBDA_ACCEPT_EXTERNAL_LAYER_ARNS"] = "true",
            ["FLOCI_SERVICES_LAMBDA_RECONCILE_CONTAINERS_ON_STARTUP"] = "false",
            ["FLOCI_SERVICES_LAMBDA_INIT_TIMEOUT_SECONDS"] = "17",
            ["FLOCI_SERVICES_LAMBDA_CONTAINER_DRAIN_TIMEOUT_SECONDS"] = "17",
            ["FLOCI_SERVICES_LAMBDA_REACTIVE_S3_SYNC_ENABLED"] = "false",
            ["FLOCI_SERVICES_LAMBDA_REACTIVE_S3_SYNC_ASYNC"] = "true",
            ["FLOCI_SERVICES_LAMBDA_RUNTIME_IMAGES__PYTHON3_12__"] = "mirror/python:custom",
            ["FLOCI_SERVICES_LAMBDA_RUNTIME_IMAGES__JAVA21_AL2023_ARM64__"] = "mirror/java:custom",
        };
        foreach (var pair in expected) { Assert.Equal(pair.Value, builder.Environments[pair.Key]); }
        var disabled = builder.WithLambda(config with { Enabled = false });
        foreach (var pair in expected) { Assert.DoesNotContain(pair.Key, disabled.Environments.Keys); }
        Assert.Single((config with { Enabled = false }).BuildEnvironment());
    }

    [Fact]
    public void StepFunctionsNondefaultPropertiesReachThePublicBuilderAndAreGatedWhenDisabled()
    {
        var config = new StepFunctionsConfig
        {
            AllowPlaintextHttp = false,
            MockConfigFile = "/mock.json",
            MaxWaitSeconds = 17,
        };
        var builder = new FlociBuilder("floci/floci:latest").WithStepFunctions(config);
        var expected = new Dictionary<string, string>
        {
            ["FLOCI_SERVICES_STEPFUNCTIONS_ALLOW_PLAINTEXT_HTTP"] = "false",
            ["FLOCI_SERVICES_STEPFUNCTIONS_MOCK_CONFIG_FILE"] = "/mock.json",
            ["FLOCI_SERVICES_STEPFUNCTIONS_MAX_WAIT_SECONDS"] = "17",
        };
        foreach (var pair in expected) { Assert.Equal(pair.Value, builder.Environments[pair.Key]); }
        var disabled = builder.WithStepFunctions(config with { Enabled = false });
        foreach (var pair in expected) { Assert.DoesNotContain(pair.Key, disabled.Environments.Keys); }
        Assert.Single((config with { Enabled = false }).BuildEnvironment());
    }

    [Fact]
    public void RdsNondefaultPropertiesReachThePublicBuilderAndAreGatedWhenDisabled()
    {
        var config = new RdsConfig
        {
            Mock = true,
            DefaultSqlServerImage = "example-value",
            IamTokenEndpointBinding = false,
            ProxyHandshakeTimeoutMillis = 17,
            ProxyBackendConnectTimeoutMillis = 17,
            ProxyMaxConnections = 17,
            AuroraAutoPauseEnabled = false,
            AuroraResumeDelayMillis = 17,
            ExportStagingBucket = "example-value",
        };
        var builder = new FlociBuilder("floci/floci:latest").WithRds(config);
        var expected = new Dictionary<string, string>
        {
            ["FLOCI_SERVICES_RDS_MOCK"] = "true",
            ["FLOCI_SERVICES_RDS_DEFAULT_SQL_SERVER_IMAGE"] = "example-value",
            ["FLOCI_SERVICES_RDS_IAM_TOKEN_ENDPOINT_BINDING"] = "false",
            ["FLOCI_SERVICES_RDS_PROXY_HANDSHAKE_TIMEOUT_MILLIS"] = "17",
            ["FLOCI_SERVICES_RDS_PROXY_BACKEND_CONNECT_TIMEOUT_MILLIS"] = "17",
            ["FLOCI_SERVICES_RDS_PROXY_MAX_CONNECTIONS"] = "17",
            ["FLOCI_SERVICES_RDS_AURORA_AUTO_PAUSE_ENABLED"] = "false",
            ["FLOCI_SERVICES_RDS_AURORA_RESUME_DELAY_MILLIS"] = "17",
            ["FLOCI_SERVICES_RDS_EXPORT_STAGING_BUCKET"] = "example-value",
        };
        foreach (var pair in expected) { Assert.Equal(pair.Value, builder.Environments[pair.Key]); }
        var disabled = builder.WithRds(config with { Enabled = false });
        foreach (var pair in expected) { Assert.DoesNotContain(pair.Key, disabled.Environments.Keys); }
        Assert.Single((config with { Enabled = false }).BuildEnvironment());
    }

    [Fact]
    public void EcsNondefaultPropertiesReachThePublicBuilderAndAreGatedWhenDisabled()
    {
        var config = new EcsConfig
        {
            PublishAwsvpcPortsToHost = true,
            HostVolumeRoots = new[] { "first", "second" },
            AllowUnsafeHostVolumes = true,
            ReconcileContainersOnStartup = false,
            ImagePullBehavior = "example-value",
            TaskRoleCredentialsEnabled = true,
            TaskRoleCredentialsTtlSeconds = 17,
            TaskRoleCredentialsPort = 17,
            TaskRoleCredentialsProxyImage = "example-value",
            DynamicAwsvpcHostPorts = true,
            HostPortBindAddress = "example-value",
            AllowPrivilegedContainers = true,
        };
        var builder = new FlociBuilder("floci/floci:latest").WithEcs(config);
        var expected = new Dictionary<string, string>
        {
            ["FLOCI_SERVICES_ECS_PUBLISH_AWSVPC_PORTS_TO_HOST"] = "true",
            ["FLOCI_SERVICES_ECS_HOST_VOLUME_ROOTS"] = "first,second",
            ["FLOCI_SERVICES_ECS_ALLOW_UNSAFE_HOST_VOLUMES"] = "true",
            ["FLOCI_SERVICES_ECS_RECONCILE_CONTAINERS_ON_STARTUP"] = "false",
            ["FLOCI_SERVICES_ECS_IMAGE_PULL_BEHAVIOR"] = "example-value",
            ["FLOCI_SERVICES_ECS_TASK_ROLE_CREDENTIALS_ENABLED"] = "true",
            ["FLOCI_SERVICES_ECS_TASK_ROLE_CREDENTIALS_TTL_SECONDS"] = "17",
            ["FLOCI_SERVICES_ECS_TASK_ROLE_CREDENTIALS_PORT"] = "17",
            ["FLOCI_SERVICES_ECS_TASK_ROLE_CREDENTIALS_PROXY_IMAGE"] = "example-value",
            ["FLOCI_SERVICES_ECS_DYNAMIC_AWSVPC_HOST_PORTS"] = "true",
            ["FLOCI_SERVICES_ECS_HOST_PORT_BIND_ADDRESS"] = "example-value",
            ["FLOCI_SERVICES_ECS_ALLOW_PRIVILEGED_CONTAINERS"] = "true",
        };
        foreach (var pair in expected) { Assert.Equal(pair.Value, builder.Environments[pair.Key]); }
        var disabled = builder.WithEcs(config with { Enabled = false });
        foreach (var pair in expected) { Assert.DoesNotContain(pair.Key, disabled.Environments.Keys); }
        Assert.Single((config with { Enabled = false }).BuildEnvironment());
    }

}
