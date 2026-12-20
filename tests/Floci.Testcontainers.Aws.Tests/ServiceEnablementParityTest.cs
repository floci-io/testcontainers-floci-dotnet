using System;
using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class ServiceEnablementParityTest
{
    public static IEnumerable<object[]> Services() => new object[][]
    {
        new object[] { new AccessAnalyzerConfig(), "ACCESSANALYZER" },
        new object[] { new AccountConfig(), "ACCOUNT" },
        new object[] { new AppIntegrationsConfig(), "APPINTEGRATIONS" },
        new object[] { new ApsConfig(), "APS" },
        new object[] { new BcmPricingCalculatorConfig(), "BCM_PRICING_CALCULATOR" },
        new object[] { new BedrockAgentCoreControlConfig(), "BEDROCK_AGENT_CORE_CONTROL" },
        new object[] { new BedrockConfig(), "BEDROCK" },
        new object[] { new BudgetsConfig(), "BUDGETS" },
        new object[] { new CloudHsmV2Config(), "CLOUDHSMV2" },
        new object[] { new CodeGuruReviewerConfig(), "CODEGURUREVIEWER" },
        new object[] { new CognitoIdentityConfig(), "COGNITOIDENTITY" },
        new object[] { new ComprehendConfig(), "COMPREHEND" },
        new object[] { new ConnectConfig(), "CONNECT" },
        new object[] { new ControlCatalogConfig(), "CONTROLCATALOG" },
        new object[] { new DataSyncConfig(), "DATASYNC" },
        new object[] { new DetectiveConfig(), "DETECTIVE" },
        new object[] { new DlmConfig(), "DLM" },
        new object[] { new DmsConfig(), "DMS" },
        new object[] { new Ec2InstanceConnectConfig(), "EC2INSTANCECONNECT" },
        new object[] { new EfsConfig(), "EFS" },
        new object[] { new ElasticBeanstalkConfig(), "ELASTICBEANSTALK" },
        new object[] { new EventBridgeV2Config(), "EVENTBRIDGEV2" },
        new object[] { new FisConfig(), "FIS" },
        new object[] { new GlobalAcceleratorConfig(), "GLOBALACCELERATOR" },
        new object[] { new GuardDutyConfig(), "GUARDDUTY" },
        new object[] { new Inspector2Config(), "INSPECTOR2" },
        new object[] { new IotDataConfig(), "IOTDATA" },
        new object[] { new LakeFormationConfig(), "LAKEFORMATION" },
        new object[] { new LightsailConfig(), "LIGHTSAIL" },
        new object[] { new Macie2Config(), "MACIE2" },
        new object[] { new MarketplaceConfig(), "MARKETPLACE" },
        new object[] { new NetworkFirewallConfig(), "NETWORKFIREWALL" },
        new object[] { new OamConfig(), "OAM" },
        new object[] { new PaymentCryptographyConfig(), "PAYMENTCRYPTOGRAPHY" },
        new object[] { new RamConfig(), "RAM" },
        new object[] { new RekognitionConfig(), "REKOGNITION" },
        new object[] { new ResourceExplorer2Config(), "RESOURCEEXPLORER2" },
        new object[] { new ResourceGroupsConfig(), "RESOURCE_GROUPS" },
        new object[] { new Route53ResolverConfig(), "ROUTE53RESOLVER" },
        new object[] { new RumConfig(), "RUM" },
        new object[] { new S3TablesConfig(), "S3TABLES" },
        new object[] { new S3VectorsConfig(), "S3VECTORS" },
        new object[] { new SecurityHubConfig(), "SECURITYHUB" },
        new object[] { new ServiceCatalogConfig(), "SERVICECATALOG" },
        new object[] { new SsoAdminConfig(), "SSOADMIN" },
        new object[] { new TranslateConfig(), "TRANSLATE" },
        new object[] { new XrayConfig(), "XRAY" },
    };

    [Theory]
    [MemberData(nameof(Services))]
    public void EnabledDefaultAndDisabledOverrideFlowThroughPublicBuilder(FlociServiceConfig config, string token)
    {
        Assert.Equal("true", config.BuildEnvironment()["FLOCI_SERVICES_" + token + "_ENABLED"]);
        Assert.Single(config.BuildEnvironment());
        var method = typeof(FlociBuilder).GetMethod("With" + config.GetType().Name.Replace("Config", ""), new[] { config.GetType() })!;
        var builder = (FlociBuilder)method.Invoke(new FlociBuilder("floci/floci:latest"), new object[] { config with { Enabled = false } })!;
        Assert.Equal("false", builder.Environments["FLOCI_SERVICES_" + token + "_ENABLED"]);
        Assert.Equal("true", builder.WithEnvironment("FLOCI_SERVICES_" + token + "_ENABLED", "true").Environments["FLOCI_SERVICES_" + token + "_ENABLED"]);
    }
}
