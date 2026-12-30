using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class DynamoDbConfigTest
{
    [Fact]
    public void DefaultsMatchUpstream()
    {
        var config = new DynamoDbConfig();

        Assert.True(config.Enabled);
    }

    [Fact]
    public void DefaultConfigEmitsEnabledFlag()
    {
        var env = new DynamoDbConfig().BuildEnvironment();

        Assert.Equal("true", env["FLOCI_SERVICES_DYNAMODB_ENABLED"]);
    }

    [Fact]
    public void DisabledConfigEmitsDisabledFlag()
    {
        var env = new DynamoDbConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_DYNAMODB_ENABLED"]);
        var key = Assert.Single(env.Keys);
        Assert.Equal("FLOCI_SERVICES_DYNAMODB_ENABLED", key);
    }

    [Fact]
    public void DefaultDynamoDbAwsTwoSixSettingsMatchUpstream()
    {
        var env = new DynamoDbConfig().BuildEnvironment();

        Assert.Equal("1", env["FLOCI_SERVICES_DYNAMODB_STREAM_SHARD_COUNT"]);
        Assert.Equal("0", env["FLOCI_SERVICES_DYNAMODB_STREAM_SHARD_ROLLOVER_SECONDS"]);
        Assert.Equal("false", env["FLOCI_SERVICES_DYNAMODB_STREAM_ITERATOR_EXPIRY_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_DYNAMODB_STREAM_RETENTION_ENABLED"]);
        Assert.Equal("1000", env["FLOCI_SERVICES_DYNAMODB_STREAM_MAX_RECORDS"]);
        Assert.Equal("false", env["FLOCI_SERVICES_DYNAMODB_TRANSACTION_CONFLICTS_ENABLED"]);
        Assert.Equal("true", env["FLOCI_SERVICES_DYNAMODB_RANDOMIZE_ATTRIBUTE_ORDER"]);
    }

    [Fact]
    public void CustomDynamoDbAwsTwoSixSettingsAreEmitted()
    {
        var env = new DynamoDbConfig
        {
            StreamShardCount = 4,
            StreamShardRolloverSeconds = 30,
            StreamIteratorExpiryEnabled = true,
            StreamRetentionEnabled = true,
            StreamMaxRecords = 500,
            TransactionConflictsEnabled = true,
            RandomizeAttributeOrder = false,
        }.BuildEnvironment();

        Assert.Equal("4", env["FLOCI_SERVICES_DYNAMODB_STREAM_SHARD_COUNT"]);
        Assert.Equal("30", env["FLOCI_SERVICES_DYNAMODB_STREAM_SHARD_ROLLOVER_SECONDS"]);
        Assert.Equal("true", env["FLOCI_SERVICES_DYNAMODB_STREAM_ITERATOR_EXPIRY_ENABLED"]);
        Assert.Equal("true", env["FLOCI_SERVICES_DYNAMODB_STREAM_RETENTION_ENABLED"]);
        Assert.Equal("500", env["FLOCI_SERVICES_DYNAMODB_STREAM_MAX_RECORDS"]);
        Assert.Equal("true", env["FLOCI_SERVICES_DYNAMODB_TRANSACTION_CONFLICTS_ENABLED"]);
        Assert.Equal("false", env["FLOCI_SERVICES_DYNAMODB_RANDOMIZE_ATTRIBUTE_ORDER"]);
    }

    [Fact]
    public void DisabledDynamoDbEmitsNoAwsTwoSixSettings()
    {
        var env = new DynamoDbConfig { Enabled = false }.BuildEnvironment();

        Assert.Equal("false", env["FLOCI_SERVICES_DYNAMODB_ENABLED"]);
        Assert.DoesNotContain("FLOCI_SERVICES_DYNAMODB_RANDOMIZE_ATTRIBUTE_ORDER", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_DYNAMODB_STREAM_ITERATOR_EXPIRY_ENABLED", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_DYNAMODB_STREAM_MAX_RECORDS", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_DYNAMODB_STREAM_RETENTION_ENABLED", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_DYNAMODB_STREAM_SHARD_COUNT", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_DYNAMODB_STREAM_SHARD_ROLLOVER_SECONDS", env.Keys);
        Assert.DoesNotContain("FLOCI_SERVICES_DYNAMODB_TRANSACTION_CONFLICTS_ENABLED", env.Keys);
    }
}
