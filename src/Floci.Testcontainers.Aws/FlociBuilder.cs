using System;
using System.Collections.Generic;
using System.IO;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Images;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <inheritdoc cref="ContainerBuilder{TBuilderEntity, TContainerEntity, TConfigurationEntity}" />
[PublicAPI]
public sealed class FlociBuilder : ContainerBuilder<FlociBuilder, FlociContainer, FlociConfiguration>
{
    private const string DefaultImage = "floci/floci:2.7.0";

    /// <summary>
    /// The default Floci image.
    /// </summary>
    [Obsolete("Pass the image to a constructor instead, e.g. new FlociBuilder(\"floci/floci:x.y.z\"). A baked-in default image will be removed in a future version.")]
    public const string FlociImage = DefaultImage;

    /// <summary>
    /// The single edge port that Floci exposes all AWS services on.
    /// </summary>
    public const ushort FlociPort = 4566;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlociBuilder" /> class using the default image.
    /// </summary>
    [Obsolete("Use a constructor that takes the image, e.g. new FlociBuilder(\"floci/floci:x.y.z\"). The parameterless constructor will be removed in a future version.")]
    public FlociBuilder()
        : this(DefaultImage)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FlociBuilder" /> class.
    /// </summary>
    /// <param name="image">
    /// The full Docker image name, including repository and tag (e.g. <c>floci/floci:x.y.z</c>).
    /// This also lets you point at a private registry mirror.
    /// </param>
    public FlociBuilder(string image)
        : this(new DockerImage(image))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FlociBuilder" /> class.
    /// </summary>
    /// <param name="image">The Docker image to use for the container.</param>
    public FlociBuilder(IImage image)
        : this(new FlociConfiguration())
    {
        DockerResourceConfiguration = Init().WithImage(image).DockerResourceConfiguration;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FlociBuilder" /> class.
    /// </summary>
    /// <param name="resourceConfiguration">The Docker resource configuration.</param>
    private FlociBuilder(FlociConfiguration resourceConfiguration)
        : base(resourceConfiguration)
    {
        DockerResourceConfiguration = resourceConfiguration;
    }

    /// <inheritdoc />
    protected override FlociConfiguration DockerResourceConfiguration { get; }

    /// <summary>
    /// Sets the default AWS region the emulator advertises.
    /// </summary>
    /// <param name="region">The AWS region, e.g. <c>eu-west-2</c>.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithRegion(string region)
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(region: region))
            .WithEnvironment("FLOCI_DEFAULT_REGION", region);
    }

    /// <summary>
    /// Sets the default AWS account id the emulator advertises.
    /// </summary>
    /// <param name="accountId">The 12-digit AWS account id.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAccountId(string accountId)
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(accountId: accountId))
            .WithEnvironment("FLOCI_DEFAULT_ACCOUNT_ID", accountId);
    }

    /// <summary>
    /// Sets the default availability zone the emulator advertises.
    /// </summary>
    /// <param name="availabilityZone">The availability zone, e.g. <c>eu-west-2a</c>.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAvailabilityZone(string availabilityZone)
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(availabilityZone: availabilityZone))
            .WithEnvironment("FLOCI_DEFAULT_AVAILABILITY_ZONE", availabilityZone);
    }

    /// <summary>
    /// Configures Floci's ACM (Certificate Manager) emulation.
    /// </summary>
    /// <param name="config">The ACM configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAcm(AcmConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's API Gateway (v1) emulation.
    /// </summary>
    /// <param name="config">The API Gateway configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithApiGateway(ApiGatewayConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's API Gateway V2 emulation.
    /// </summary>
    /// <param name="config">The API Gateway V2 configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithApiGatewayV2(ApiGatewayV2Config config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's AppConfig emulation.
    /// </summary>
    /// <param name="config">The AppConfig configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAppConfig(AppConfigConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's AppConfig Data emulation.
    /// </summary>
    /// <param name="config">The AppConfig Data configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAppConfigData(AppConfigDataConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's AppSync emulation.
    /// </summary>
    /// <param name="config">The AppSync configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAppSync(AppSyncConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's EC2 Auto Scaling emulation. Auto Scaling is a standalone service in Floci
    /// (independent of EC2) and is enabled by default.
    /// </summary>
    /// <param name="config">The Auto Scaling configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAutoScaling(AutoScalingConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's CloudFormation emulation.
    /// </summary>
    /// <param name="config">The CloudFormation configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCloudFormation(CloudFormationConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's CloudTrail emulation.
    /// </summary>
    /// <param name="config">The CloudTrail configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCloudTrail(CloudTrailConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Cloud Map (service discovery) emulation.
    /// </summary>
    /// <param name="config">The Cloud Map configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCloudMap(CloudMapConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Athena emulation.
    /// </summary>
    /// <param name="config">The Athena configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAthena(AthenaConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's CloudWatch Logs emulation.
    /// </summary>
    /// <param name="config">The CloudWatch Logs configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCloudWatchLogs(CloudWatchLogsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's AWS Backup emulation.
    /// </summary>
    /// <param name="config">The Backup configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithBackup(BackupConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's AWS Batch emulation.
    /// </summary>
    /// <param name="config">The Batch configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithBatch(BatchConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's CloudWatch Metrics emulation.
    /// </summary>
    /// <param name="config">The CloudWatch Metrics configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCloudWatchMetrics(CloudWatchMetricsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's BCM Data Exports emulation.
    /// </summary>
    /// <param name="config">The BCM Data Exports configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithBcmDataExports(BcmDataExportsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Cognito emulation.
    /// </summary>
    /// <param name="config">The Cognito configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCognito(CognitoConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Bedrock Runtime emulation.
    /// </summary>
    /// <param name="config">The Bedrock Runtime configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithBedrockRuntime(BedrockRuntimeConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's DynamoDB emulation.
    /// </summary>
    /// <param name="config">The DynamoDB configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithDynamoDb(DynamoDbConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's CloudFront emulation.
    /// </summary>
    /// <param name="config">The CloudFront configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCloudFront(CloudFrontConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's EC2 emulation. In real mode (the default) the Docker socket is mounted
    /// so Floci can back instances with containers; in mock mode no socket is needed.
    /// </summary>
    /// <param name="config">The EC2 configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithEc2(Ec2Config config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's CodeBuild emulation. Container-based: mounts the Docker socket so Floci
    /// can run each build inside a spawned container.
    /// </summary>
    /// <param name="config">The CodeBuild configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCodeBuild(CodeBuildConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's CodeDeploy emulation.
    /// </summary>
    /// <param name="config">The CodeDeploy configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCodeDeploy(CodeDeployConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's ECR emulation. Container-based: mounts the Docker socket and publishes
    /// the registry port range so the backing registry container is reachable from the host.
    /// </summary>
    /// <param name="config">The ECR configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithEcr(EcrConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's AWS Config emulation.
    /// </summary>
    /// <param name="config">The AWS Config configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithAwsConfig(AwsConfigConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's ECS emulation. In real mode (the default) the Docker socket is mounted
    /// so Floci can spawn task containers; in mock mode no socket is needed.
    /// </summary>
    /// <param name="config">The ECS configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithEcs(EcsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's EKS emulation. In real mode (the default) the Docker socket is mounted so
    /// Floci can spawn a k3s container per cluster, publishing its API server on a host port; in
    /// mock mode clusters return ACTIVE without starting any container.
    /// </summary>
    /// <param name="config">The EKS configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithEks(EksConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's EMR (Elastic MapReduce) emulation.
    /// </summary>
    /// <param name="config">The EMR configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithEmr(EmrConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Cost Explorer emulation.
    /// </summary>
    /// <param name="config">The Cost Explorer configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCostExplorer(CostExplorerConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's ElastiCache emulation. Container-based: mounts the Docker socket and
    /// publishes the proxy port range so spawned Valkey/Memcached containers are reachable from
    /// the host.
    /// </summary>
    /// <param name="config">The ElastiCache configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithElastiCache(ElastiCacheConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Cost and Usage Reports (CUR) emulation.
    /// </summary>
    /// <param name="config">The CUR configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithCur(CurConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's EventBridge emulation.
    /// </summary>
    /// <param name="config">The EventBridge configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithEventBridge(EventBridgeConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's ELBv2 (Elastic Load Balancing v2) emulation.
    /// </summary>
    /// <param name="config">The ELBv2 configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithElbV2(ElbV2Config config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Firehose emulation.
    /// </summary>
    /// <param name="config">The Firehose configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithFirehose(FirehoseConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's EventBridge Pipes emulation.
    /// </summary>
    /// <param name="config">The Pipes configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithPipes(PipesConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Glue emulation.
    /// </summary>
    /// <param name="config">The Glue configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithGlue(GlueConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Pricing emulation.
    /// </summary>
    /// <param name="config">The Pricing configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithPricing(PricingConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's IAM emulation.
    /// </summary>
    /// <param name="config">The IAM configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithIam(IamConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Route 53 emulation.
    /// </summary>
    /// <param name="config">The Route 53 configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithRoute53(Route53Config config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Kinesis emulation.
    /// </summary>
    /// <param name="config">The Kinesis configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithKinesis(KinesisConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's KMS emulation.
    /// </summary>
    /// <param name="config">The KMS configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithKms(KmsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Textract emulation.
    /// </summary>
    /// <param name="config">The Textract configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithTextract(TextractConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Transcribe emulation.
    /// </summary>
    /// <param name="config">The Transcribe configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithTranscribe(TranscribeConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Transfer Family emulation.
    /// </summary>
    /// <param name="config">The Transfer Family configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithTransferFamily(TransferFamilyConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Lambda emulation. Container-based: mounts the Docker socket so Floci can
    /// run each function's runtime container.
    /// </summary>
    /// <param name="config">The Lambda configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithLambda(LambdaConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's MSK (Managed Streaming for Apache Kafka) emulation. Container-based:
    /// mounts the Docker socket so Floci can spawn a Redpanda broker container per cluster (unless
    /// mock mode is enabled).
    /// </summary>
    /// <param name="config">The MSK configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithMsk(MskConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Neptune emulation. Container-based: mounts the Docker socket and publishes
    /// the proxy port range so the spawned Gremlin Server is reachable from the host.
    /// </summary>
    /// <param name="config">The Neptune configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithNeptune(NeptuneConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's OpenSearch emulation. Container-based: mounts the Docker socket and
    /// publishes the proxy port range so spawned OpenSearch containers are reachable from the host
    /// (unless mock mode is enabled).
    /// </summary>
    /// <param name="config">The OpenSearch configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithOpenSearch(OpenSearchConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's RDS emulation. Container-based: mounts the Docker socket and publishes
    /// the proxy port range so spawned database containers are reachable from the host.
    /// </summary>
    /// <param name="config">The RDS configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithRds(RdsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's RDS Data API emulation.
    /// </summary>
    /// <param name="config">The RDS Data API configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithRdsData(RdsDataConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Resource Groups Tagging emulation.
    /// </summary>
    /// <param name="config">The Resource Groups Tagging configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithResourceGroupsTagging(ResourceGroupsTaggingConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's S3 emulation.
    /// </summary>
    /// <param name="config">The S3 configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithS3(S3Config config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's EventBridge Scheduler emulation.
    /// </summary>
    /// <param name="config">The Scheduler configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithScheduler(SchedulerConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Secrets Manager emulation.
    /// </summary>
    /// <param name="config">The Secrets Manager configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithSecretsManager(SecretsManagerConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's SSM emulation.
    /// </summary>
    /// <param name="config">The SSM configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithSsm(SsmConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's SES emulation.
    /// </summary>
    /// <remarks>SES and SES v2 share one service switch. This method replaces SMTP settings;
    /// the most recent SES or SES v2 configuration selects the shared Enabled value.</remarks>
    /// <param name="config">The SES configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithSes(SesConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's SES v2 emulation.
    /// </summary>
    /// <remarks>Changes only the shared SES Enabled switch when SMTP settings were configured
    /// through WithSes; those settings remain available when the service is enabled again.</remarks>
    /// <param name="config">The SES v2 configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithSesV2(SesV2Config config) => WithServiceConfig(
        DockerResourceConfiguration.ServiceConfigs.Get(config.EnvPrefix) is SesConfig existing
            ? existing with { Enabled = config.Enabled }
            : config);

    /// <summary>
    /// Configures Floci's SNS emulation.
    /// </summary>
    /// <param name="config">The SNS configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithSns(SnsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's Step Functions emulation.
    /// </summary>
    /// <param name="config">The Step Functions configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithStepFunctions(StepFunctionsConfig config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's WAF v2 emulation.
    /// </summary>
    /// <param name="config">The WAF v2 configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithWafV2(WafV2Config config) => WithServiceConfig(config);

    /// <summary>
    /// Configures Floci's SQS emulation.
    /// </summary>
    /// <param name="config">The SQS configuration.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithSqs(SqsConfig config)
    {
        return WithServiceConfig(config);
    }

    /// <summary>
    /// Applies a per-service configuration by translating it to the corresponding
    /// <c>FLOCI_SERVICES_*</c> environment variables.
    /// </summary>
    /// <param name="config">The service configuration to apply.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    private FlociBuilder WithServiceConfig(FlociServiceConfig config)
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(FlociServiceConfigs.Empty.With(config)));
    }

    /// <summary>
    /// Mounts the Docker socket into the Floci container so it can spawn sibling containers
    /// (required by container-based services such as RDS and Lambda). The source path respects
    /// the standard <c>TESTCONTAINERS_DOCKER_SOCKET_OVERRIDE</c> environment variable, falling
    /// back to the conventional <c>/var/run/docker.sock</c> — so it works on native Linux Docker
    /// and VM-based setups (Colima, etc.) without any host-specific code.
    /// </summary>
    /// <summary>
    /// Always mounts the host Docker socket at <paramref name="hostSocketPath" />, whatever the
    /// enabled services need. By default the socket is mounted only when an enabled service
    /// spawns sibling containers (see <see cref="AwsCloud.Descriptor" />), decided from the
    /// container's final environment when <see cref="Build" /> runs.
    /// </summary>
    /// <param name="hostSocketPath">The host socket; defaults to <c>TESTCONTAINERS_DOCKER_SOCKET_OVERRIDE</c> or <c>/var/run/docker.sock</c>.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithDockerSocket(string? hostSocketPath = null)
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(dockerSocket: hostSocketPath ?? FlociHost.HostDockerSocket()));
    }

    /// <summary>
    /// Never mounts the host Docker socket, even when an enabled service would need it.
    /// </summary>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithoutDockerSocket()
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(dockerSocket: string.Empty));
    }

    /// <summary>
    /// Sets the prefix of the sibling containers' names. Without it, each <see cref="Build" /> picks
    /// a unique <c>tc-xxxxxxxx</c> one, so containers never share sibling names, even when built
    /// from the same builder.
    /// </summary>
    /// <param name="resourceNamespace">The namespace.</param>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    public FlociBuilder WithResourceNamespace(string resourceNamespace)
    {
        return WithEnvironment(AwsCloud.Descriptor.ResourceNamespaceEnv, resourceNamespace);
    }

    /// <summary>
    /// Gets the container environment as it stands.
    /// </summary>
    internal IReadOnlyDictionary<string, string> Environments =>
        DockerResourceConfiguration.ServiceConfigs.Environment(DockerResourceConfiguration.Environments);

    /// <summary>
    /// Returns this builder with the environment variables and fixed host ports of its service
    /// configs written to the container configuration. <see cref="Build" /> calls it first; until
    /// then they are only kept, so that a config can still be replaced whole. Variables set with
    /// <c>WithEnvironment</c> are left as they are.
    /// </summary>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    internal FlociBuilder WithServiceSettings()
    {
        var builder = this;
        var explicitEnvironment = DockerResourceConfiguration.Environments;
        foreach (var entry in Environments)
        {
            if (!explicitEnvironment.ContainsKey(entry.Key) || EnvironmentAliases.IsAliased(entry.Key))
            {
                builder = builder.WithEnvironment(entry.Key, entry.Value);
            }
        }

        foreach (var port in DockerResourceConfiguration.ServiceConfigs.RandomHostPorts(Environments))
        {
            if (!HasCallerPortBinding(port)) { builder = builder.WithPortBinding(port, true); }
        }

        foreach (var port in DockerResourceConfiguration.ServiceConfigs.EffectiveFixedHostPorts(Environments))
        {
            if (!HasCallerPortBinding(port)) { builder = builder.WithPortBinding(port, port); }
        }

        foreach (var mapping in EffectiveServiceResourceMappings)
        {
            builder = builder.WithResourceMapping(mapping.Value, FilePath.Of(mapping.Key));
        }
        return builder;
    }

    /// <summary>Gets the configured TCP bindings for builder behavior tests.</summary>
    internal IReadOnlyDictionary<string, string> ServicePortBindings => DockerResourceConfiguration.PortBindings;

    /// <summary>Whether the caller supplied a binding for this TCP listener.</summary>
    private bool HasCallerPortBinding(int port) => DockerResourceConfiguration.PortBindings.ContainsKey(port.ToString(System.Globalization.CultureInfo.InvariantCulture))
        || DockerResourceConfiguration.PortBindings.ContainsKey(port.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/tcp");

    /// <summary>Gets owned generated files after explicit caller destination precedence.</summary>
    internal IEnumerable<KeyValuePair<string, byte[]>> EffectiveServiceResourceMappings =>
        DockerResourceConfiguration.ServiceConfigs.EffectiveResourceMappings(Environments, DockerResourceConfiguration.Environments);

    /// <summary>
    /// Points RDS endpoints at the Docker host, as the Java module does, unless RDS is disabled or
    /// <see cref="RdsConfig.EndpointHost" /> (or a raw <c>FLOCI_SERVICES_RDS_ENDPOINT_HOST</c>) is set.
    /// Without it Floci advertises the database container's bridge address, which only a Linux host
    /// can reach. Inside a container (Docker-in-Docker) that bridge address is the reachable one, so
    /// nothing is set there.
    /// </summary>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    internal FlociBuilder WithReachableRdsEndpoint()
    {
        var env = Environments;
        var key = AwsCloud.Descriptor.ServiceEnv("RDS", "ENDPOINT_HOST");
        if (env.ContainsKey(key)
            || (env.TryGetValue(AwsCloud.Descriptor.ServiceEnv("RDS", "ENABLED"), out var enabled)
                && !string.Equals(enabled, "true", StringComparison.OrdinalIgnoreCase)))
        {
            return this;
        }

        var host = DockerHost(
            TestcontainersSettings.DockerHostOverride,
            File.Exists("/.dockerenv"),
            DockerResourceConfiguration.DockerEndpointAuthConfig?.Endpoint);
        return host is null ? this : WithEnvironment(key, host);
    }

    /// <summary>
    /// Gets the host a test process reaches published ports on: the Testcontainers host override,
    /// otherwise nothing inside a container (the bridge address is the reachable one there),
    /// otherwise the host of a tcp/http Docker endpoint, otherwise <c>127.0.0.1</c>.
    /// </summary>
    /// <param name="hostOverride">The Testcontainers host override, if any.</param>
    /// <param name="inContainer">Whether this process runs inside a container.</param>
    /// <param name="endpoint">The Docker endpoint.</param>
    /// <returns>The host, or <see langword="null" /> to leave Floci's default.</returns>
    internal static string? DockerHost(string? hostOverride, bool inContainer, Uri? endpoint)
    {
        if (!string.IsNullOrEmpty(hostOverride))
        {
            return hostOverride;
        }

        if (inContainer)
        {
            return null;
        }

        return endpoint is not null && endpoint.Scheme is "tcp" or "http" or "https" ? endpoint.Host : "127.0.0.1";
    }

    /// <summary>
    /// Gets the resource namespace set so far, or <see langword="null" /> when <see cref="Build" />
    /// will pick a fresh one.
    /// </summary>
    internal string? ResourceNamespace =>
        Environments.TryGetValue(AwsCloud.Descriptor.ResourceNamespaceEnv, out var ns) ? ns : null;

    /// <summary>
    /// Returns this builder with a fresh resource namespace unless one is already set (through
    /// <see cref="WithResourceNamespace" /> or <c>WithEnvironment</c>). <see cref="Build" /> calls it,
    /// so every built container gets its own.
    /// </summary>
    /// <returns>A configured instance of <see cref="FlociBuilder" />.</returns>
    internal FlociBuilder WithDefaultResourceNamespace()
    {
        return ResourceNamespace is null ? WithResourceNamespace(CloudDescriptor.NewNamespace()) : this;
    }

    /// <summary>
    /// Gets the host Docker socket the built container will mount, or <see langword="null" />.
    /// </summary>
    /// <returns>The host socket path, or <see langword="null" /> when none is mounted.</returns>
    internal string? DockerSocketMount()
    {
        var forced = DockerResourceConfiguration.DockerSocket;
        if (forced is not null)
        {
            return forced.Length == 0 ? null : forced;
        }

        return AwsCloud.Descriptor.DockerSocketRequired(Environments)
            ? FlociHost.HostDockerSocket()
            : null;
    }

    /// <inheritdoc />
    public override FlociContainer Build()
    {
        Validate();
        var builder = WithServiceSettings().WithDefaultResourceNamespace().WithReachableRdsEndpoint();
        var socket = builder.DockerSocketMount();
        builder = socket is null ? builder : builder.WithBindMount(socket, FlociHost.ContainerDockerSocket);
        return new FlociContainer(builder.DockerResourceConfiguration);
    }

    /// <inheritdoc />
    protected override FlociBuilder Init()
    {
        return base.Init()
            .WithPortBinding(FlociPort, true)
            .WithWaitStrategy(Wait.ForUnixContainer().AddCustomWaitStrategy(FlociReadiness.UntilHealthy(AwsCloud.Descriptor)));
    }

    /// <summary>Applies the AccessAnalyzer service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithAccessAnalyzer(AccessAnalyzerConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Account service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithAccount(AccountConfig config) => WithServiceConfig(config);

    /// <summary>Applies the AppIntegrations service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithAppIntegrations(AppIntegrationsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Aps service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithAps(ApsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the BcmPricingCalculator service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithBcmPricingCalculator(BcmPricingCalculatorConfig config) => WithServiceConfig(config);

    /// <summary>Applies the BedrockAgentCoreControl service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithBedrockAgentCoreControl(BedrockAgentCoreControlConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Bedrock service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithBedrock(BedrockConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Budgets service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithBudgets(BudgetsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the CloudHsmV2 service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithCloudHsmV2(CloudHsmV2Config config) => WithServiceConfig(config);

    /// <summary>Applies the CodeGuruReviewer service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithCodeGuruReviewer(CodeGuruReviewerConfig config) => WithServiceConfig(config);

    /// <summary>Applies the CognitoIdentity service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithCognitoIdentity(CognitoIdentityConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Comprehend service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithComprehend(ComprehendConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Connect service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithConnect(ConnectConfig config) => WithServiceConfig(config);

    /// <summary>Applies the ControlCatalog service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithControlCatalog(ControlCatalogConfig config) => WithServiceConfig(config);

    /// <summary>Applies the DataSync service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithDataSync(DataSyncConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Detective service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithDetective(DetectiveConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Dlm service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithDlm(DlmConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Dms service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithDms(DmsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Ec2InstanceConnect service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithEc2InstanceConnect(Ec2InstanceConnectConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Efs service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithEfs(EfsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the ElasticBeanstalk service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithElasticBeanstalk(ElasticBeanstalkConfig config) => WithServiceConfig(config);

    /// <summary>Applies the EventBridgeV2 service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithEventBridgeV2(EventBridgeV2Config config) => WithServiceConfig(config);

    /// <summary>Applies the Fis service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithFis(FisConfig config) => WithServiceConfig(config);

    /// <summary>Applies the GlobalAccelerator service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithGlobalAccelerator(GlobalAcceleratorConfig config) => WithServiceConfig(config);

    /// <summary>Applies the GuardDuty service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithGuardDuty(GuardDutyConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Inspector2 service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithInspector2(Inspector2Config config) => WithServiceConfig(config);

    /// <summary>Applies the IotData service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithIotData(IotDataConfig config) => WithServiceConfig(config);

    /// <summary>Applies the LakeFormation service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithLakeFormation(LakeFormationConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Lightsail service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithLightsail(LightsailConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Macie2 service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithMacie2(Macie2Config config) => WithServiceConfig(config);

    /// <summary>Applies the Marketplace service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithMarketplace(MarketplaceConfig config) => WithServiceConfig(config);

    /// <summary>Applies the NetworkFirewall service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithNetworkFirewall(NetworkFirewallConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Oam service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithOam(OamConfig config) => WithServiceConfig(config);

    /// <summary>Applies the PaymentCryptography service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithPaymentCryptography(PaymentCryptographyConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Ram service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithRam(RamConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Rekognition service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithRekognition(RekognitionConfig config) => WithServiceConfig(config);

    /// <summary>Applies the ResourceExplorer2 service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithResourceExplorer2(ResourceExplorer2Config config) => WithServiceConfig(config);

    /// <summary>Applies the ResourceGroups service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithResourceGroups(ResourceGroupsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Route53Resolver service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithRoute53Resolver(Route53ResolverConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Rum service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithRum(RumConfig config) => WithServiceConfig(config);

    /// <summary>Applies the S3Tables service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithS3Tables(S3TablesConfig config) => WithServiceConfig(config);

    /// <summary>Applies the S3Vectors service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithS3Vectors(S3VectorsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the SecurityHub service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithSecurityHub(SecurityHubConfig config) => WithServiceConfig(config);

    /// <summary>Applies the ServiceCatalog service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithServiceCatalog(ServiceCatalogConfig config) => WithServiceConfig(config);

    /// <summary>Applies the SsoAdmin service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithSsoAdmin(SsoAdminConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Translate service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithTranslate(TranslateConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Xray service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithXray(XrayConfig config) => WithServiceConfig(config);

    /// <summary>Applies the ApplicationAutoScaling service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithApplicationAutoScaling(ApplicationAutoScalingConfig config) => WithServiceConfig(config);

    /// <summary>Applies the BedrockAgentCore service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithBedrockAgentCore(BedrockAgentCoreConfig config) => WithServiceConfig(config);

    /// <summary>Applies the CloudControl service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithCloudControl(CloudControlConfig config) => WithServiceConfig(config);

    /// <summary>Applies the CodePipeline service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithCodePipeline(CodePipelineConfig config) => WithServiceConfig(config);

    /// <summary>Applies the ControlTower service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithControlTower(ControlTowerConfig config) => WithServiceConfig(config);

    /// <summary>Applies the IdentityStore service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithIdentityStore(IdentityStoreConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Iot service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithIot(IotConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Organizations service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithOrganizations(OrganizationsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the QuickSight service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithQuickSight(QuickSightConfig config) => WithServiceConfig(config);

    /// <summary>Applies the RedshiftData service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithRedshiftData(RedshiftDataConfig config) => WithServiceConfig(config);

    /// <summary>Applies the RedshiftServerless service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithRedshiftServerless(RedshiftServerlessConfig config) => WithServiceConfig(config);

    /// <summary>Applies the ServiceQuotas service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithServiceQuotas(ServiceQuotasConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Signer service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithSigner(SignerConfig config) => WithServiceConfig(config);

    /// <summary>Applies the SsoOidc service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithSsoOidc(SsoOidcConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Swf service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithSwf(SwfConfig config) => WithServiceConfig(config);

    /// <summary>Applies the AmazonMq service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithAmazonMq(AmazonMqConfig config) => WithServiceConfig(config);

    /// <summary>Applies the CodeArtifact service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithCodeArtifact(CodeArtifactConfig config) => WithServiceConfig(config);

    /// <summary>Applies the DocumentDb service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithDocumentDb(DocumentDbConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Dsql service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithDsql(DsqlConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Elb service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithElb(ElbConfig config) => WithServiceConfig(config);

    /// <summary>Applies the EmrServerless service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithEmrServerless(EmrServerlessConfig config) => WithServiceConfig(config);

    /// <summary>Applies the EmrContainers (EMR on EKS) service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithEmrContainers(EmrContainersConfig config) => WithServiceConfig(config);

    /// <summary>Applies the KinesisAnalytics service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithKinesisAnalytics(KinesisAnalyticsConfig config) => WithServiceConfig(config);

    /// <summary>Applies the MemoryDb service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithMemoryDb(MemoryDbConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Mwaa service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithMwaa(MwaaConfig config) => WithServiceConfig(config);

    /// <summary>Applies the Redshift service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithRedshift(RedshiftConfig config) => WithServiceConfig(config);

    /// <summary>Applies the SageMaker service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithSageMaker(SageMakerConfig config) => WithServiceConfig(config);

    /// <summary>Applies the TimestreamInfluxDb service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithTimestreamInfluxDb(TimestreamInfluxDbConfig config) => WithServiceConfig(config);

    /// <summary>Applies the VerifiedPermissions service settings.</summary>
    /// <param name="config">The service settings.</param>
    /// <returns>The configured builder.</returns>
    public FlociBuilder WithVerifiedPermissions(VerifiedPermissionsConfig config) => WithServiceConfig(config);

    /// <inheritdoc />
    protected override FlociBuilder Clone(IResourceConfiguration<CreateContainerParameters> resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override FlociBuilder Clone(IContainerConfiguration resourceConfiguration)
    {
        return Merge(DockerResourceConfiguration, new FlociConfiguration(resourceConfiguration));
    }

    /// <inheritdoc />
    protected override FlociBuilder Merge(FlociConfiguration oldValue, FlociConfiguration newValue)
    {
        return new FlociBuilder(new FlociConfiguration(oldValue, newValue));
    }
}
