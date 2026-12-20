using System;
using System.Collections.Generic;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class TypedSettingsParityTest
{
    public static IEnumerable<object[]> Settings() => new object[][]
    {
        new object[] { new AciConfig(), "BasePort", 37, "BASE_PORT", "37" },
        new object[] { new AcrConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
        new object[] { new AcrConfig(), "BasePort", 37, "BASE_PORT", "37" },
        new object[] { new AksConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
        new object[] { new AksConfig(), "ApiServerBasePort", 37, "API_SERVER_BASE_PORT", "37" },
        new object[] { new AksConfig(), "KeepRunningOnShutdown", !new AksConfig().KeepRunningOnShutdown, "KEEP_RUNNING_ON_SHUTDOWN", !new AksConfig().KeepRunningOnShutdown ? "true" : "false" },
        new object[] { new ArmConfig(), "DefaultSubscriptionId", "custom-value", "DEFAULT_SUBSCRIPTION_ID", "custom-value" },
        new object[] { new BlobConfig(), "HierarchicalNamespaceAccounts", new[] { "one", "two" }, "HIERARCHICAL_NAMESPACE_ACCOUNTS", "one,two" },
        new object[] { new ContainerAppsConfig(), "DnsSuffix", "custom-value", "DNS_SUFFIX", "custom-value" },
        new object[] { new ContainerAppsConfig(), "IngressTimeoutSeconds", 37, "INGRESS_TIMEOUT_SECONDS", "37" },
        new object[] { new CosmosConfig(), "EngineStartup", "custom-value", "ENGINES_STARTUP", "custom-value" },
        new object[] { new CosmosConfig(), "MongoDb", !new CosmosConfig().MongoDb, "ENGINES_MONGODB_ENABLED", !new CosmosConfig().MongoDb ? "true" : "false" },
        new object[] { new CosmosConfig(), "PostgreSql", !new CosmosConfig().PostgreSql, "ENGINES_POSTGRESQL_ENABLED", !new CosmosConfig().PostgreSql ? "true" : "false" },
        new object[] { new CosmosConfig(), "Cassandra", !new CosmosConfig().Cassandra, "ENGINES_CASSANDRA_ENABLED", !new CosmosConfig().Cassandra ? "true" : "false" },
        new object[] { new CosmosConfig(), "Gremlin", !new CosmosConfig().Gremlin, "ENGINES_GREMLIN_ENABLED", !new CosmosConfig().Gremlin ? "true" : "false" },
        new object[] { new EntraConfig(), "DefaultTenantId", "custom-value", "DEFAULT_TENANT_ID", "custom-value" },
        new object[] { new EntraConfig(), "Issuer", "custom-value", "ISSUER", "custom-value" },
        new object[] { new EntraConfig(), "TokenLifetimeSeconds", 37L, "TOKEN_LIFETIME_SECONDS", "37" },
        new object[] { new EntraConfig(), "ValidateTokens", !new EntraConfig().ValidateTokens, "VALIDATE_TOKENS", !new EntraConfig().ValidateTokens ? "true" : "false" },
        new object[] { new EntraConfig(), "ValidateClientCredentials", !new EntraConfig().ValidateClientCredentials, "VALIDATE_CLIENT_CREDENTIALS", !new EntraConfig().ValidateClientCredentials ? "true" : "false" },
        new object[] { new EntraConfig(), "ValidateUserCredentials", !new EntraConfig().ValidateUserCredentials, "VALIDATE_USER_CREDENTIALS", !new EntraConfig().ValidateUserCredentials ? "true" : "false" },
        new object[] { new EntraConfig(), "SigningKeyPath", "custom-value", "SIGNING_KEY_PATH", "custom-value" },
        new object[] { new EventGridConfig(), "DefaultRegion", "custom-value", "DEFAULT_REGION", "custom-value" },
        new object[] { new EventGridConfig(), "MaxDeliveryAttempts", 37, "MAX_DELIVERY_ATTEMPTS", "37" },
        new object[] { new EventHubConfig(), "DefaultNamespace", "custom-value", "DEFAULT_NAMESPACE", "custom-value" },
        new object[] { new EventHubConfig(), "Entities", "custom-value", "ENTITIES", "custom-value" },
        new object[] { new EventHubConfig(), "AmqpPort", 37, "AMQP_PORT", "37" },
        new object[] { new EventHubConfig(), "AmqpTlsPort", 37, "AMQP_TLS_PORT", "37" },
        new object[] { new EventHubConfig(), "KafkaEnabled", !new EventHubConfig().KafkaEnabled, "KAFKA_ENABLED", !new EventHubConfig().KafkaEnabled ? "true" : "false" },
        new object[] { new EventHubConfig(), "KafkaPort", 37, "KAFKA_PORT", "37" },
        new object[] { new EventHubConfig(), "ArtemisImage", "custom-value", "ARTEMIS_IMAGE", "custom-value" },
        new object[] { new EventHubConfig(), "RedpandaImage", "custom-value", "REDPANDA_IMAGE", "custom-value" },
        new object[] { new EventHubConfig(), "ConsumerGroups", "custom-value", "CONSUMER_GROUPS", "custom-value" },
        new object[] { new FunctionsConfig(), "CodePath", "custom-value", "CODE_PATH", "custom-value" },
        new object[] { new FunctionsConfig(), "Ephemeral", !new FunctionsConfig().Ephemeral, "EPHEMERAL", !new FunctionsConfig().Ephemeral ? "true" : "false" },
        new object[] { new FunctionsConfig(), "ContainerIdleTimeoutSeconds", 37, "CONTAINER_IDLE_TIMEOUT_SECONDS", "37" },
        new object[] { new ManagedIdentityConfig(), "SystemAssignedScope", "custom-value", "SYSTEM_ASSIGNED_SCOPE", "custom-value" },
        new object[] { new ManagedIdentityConfig(), "AppServiceEnabled", !new ManagedIdentityConfig().AppServiceEnabled, "APP_SERVICE_ENABLED", !new ManagedIdentityConfig().AppServiceEnabled ? "true" : "false" },
        new object[] { new ManagedIdentityConfig(), "AppServicePath", "custom-value", "APP_SERVICE_PATH", "custom-value" },
        new object[] { new ManagedIdentityConfig(), "AppServiceHeaderSecret", "custom-value", "APP_SERVICE_HEADER_SECRET", "custom-value" },
        new object[] { new MariaDbConfig(), "Image", "custom-value", "IMAGE", "custom-value" },
        new object[] { new MariaDbConfig(), "StartupTimeoutSeconds", 37, "STARTUP_TIMEOUT_SECONDS", "37" },
        new object[] { new MariaDbConfig(), "DefaultPort", 37, "DEFAULT_PORT", "37" },
        new object[] { new MonitorConfig(), "ActivityLogEnabled", !new MonitorConfig().ActivityLogEnabled, "ACTIVITY_LOG_ENABLED", !new MonitorConfig().ActivityLogEnabled ? "true" : "false" },
        new object[] { new MonitorConfig(), "ActivityLogCapacity", 37, "ACTIVITY_LOG_CAPACITY", "37" },
        new object[] { new MonitorConfig(), "ActivityLogPageSize", 37, "ACTIVITY_LOG_PAGE_SIZE", "37" },
        new object[] { new MySqlConfig(), "Image", "custom-value", "IMAGE", "custom-value" },
        new object[] { new MySqlConfig(), "StartupTimeoutSeconds", 37, "STARTUP_TIMEOUT_SECONDS", "37" },
        new object[] { new MySqlConfig(), "DefaultPort", 37, "DEFAULT_PORT", "37" },
        new object[] { new PolicyConfig(), "Enforcement", !new PolicyConfig().Enforcement, "ENFORCEMENT", !new PolicyConfig().Enforcement ? "true" : "false" },
        new object[] { new PolicyConfig(), "Insights", !new PolicyConfig().Insights, "INSIGHTS", !new PolicyConfig().Insights ? "true" : "false" },
        new object[] { new PostgresConfig(), "Image", "custom-value", "IMAGE", "custom-value" },
        new object[] { new PostgresConfig(), "StartupTimeoutSeconds", 37, "STARTUP_TIMEOUT_SECONDS", "37" },
        new object[] { new PostgresConfig(), "DefaultPort", 37, "DEFAULT_PORT", "37" },
        new object[] { new RedisConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
        new object[] { new RedisConfig(), "BasePort", 37, "BASE_PORT", "37" },
        new object[] { new RedisConfig(), "MaxMemory", "custom-value", "MAX_MEMORY", "custom-value" },
        new object[] { new RedisConfig(), "TlsEnabled", !new RedisConfig().TlsEnabled, "TLS_ENABLED", !new RedisConfig().TlsEnabled ? "true" : "false" },
        new object[] { new ServiceBusConfig(), "StartOnBoot", !new ServiceBusConfig().StartOnBoot, "START_ON_BOOT", !new ServiceBusConfig().StartOnBoot ? "true" : "false" },
        new object[] { new ServiceBusConfig(), "AmqpPort", 37, "AMQP_PORT", "37" },
        new object[] { new ServiceBusConfig(), "AmqpTlsPort", 37, "AMQP_TLS_PORT", "37" },
        new object[] { new ServiceBusConfig(), "ArtemisImage", "custom-value", "ARTEMIS_IMAGE", "custom-value" },
        new object[] { new ServiceBusConfig(), "MaxDeliveryCount", 37, "MAX_DELIVERY_COUNT", "37" },
        new object[] { new ServiceBusConfig(), "LockDurationSeconds", 37L, "LOCK_DURATION_SECONDS", "37" },
        new object[] { new SignalRConfig(), "AccessKey", "custom-value", "ACCESS_KEY", "custom-value" },
        new object[] { new SqlConfig(), "AcceptEula", "custom-value", "ACCEPT_EULA", "custom-value" },
        new object[] { new SqlConfig(), "Image", "custom-value", "IMAGE", "custom-value" },
        new object[] { new SqlConfig(), "SaPassword", "custom-value", "SA_PASSWORD", "custom-value" },
        new object[] { new SqlConfig(), "StartupTimeoutSeconds", 37, "STARTUP_TIMEOUT_SECONDS", "37" },
        new object[] { new SqlConfig(), "DefaultPort", 37, "DEFAULT_PORT", "37" },
        new object[] { new VmConfig(), "DefaultImage", "custom-value", "DEFAULT_IMAGE", "custom-value" },
    };

    [Theory]
    [MemberData(nameof(Settings))]
    public void NonDefaultPropertyFlowsThroughPublicBuilderAndReplacementRemovesIt(FlociServiceConfig config, string property, object value, string setting, string expected)
    {
        config.GetType().GetProperty(property)!.SetValue(config, value);
        var name = config.GetType().Name.Replace("Config", "");
        if (name.StartsWith("Az", StringComparison.Ordinal)) { name = name.Substring("Az".Length); }
        var method = typeof(FlociAzBuilder).GetMethod("With" + name, new[] { config.GetType() })!;
        var builder = (FlociAzBuilder)method.Invoke(new FlociAzBuilder("floci/floci-az:latest"), new object[] { config })!;
        var key = config.EnvPrefix + setting;
        Assert.Equal(expected, builder.Environments[key]);
        var disabled = config with { Enabled = false };
        var replaced = (FlociAzBuilder)method.Invoke(builder, new object[] { disabled })!;
        Assert.DoesNotContain(key, replaced.Environments.Keys);
        var explicitValue = builder.WithEnvironment(key, "caller");
        Assert.Equal("caller", explicitValue.Environments[key]);
    }
}
