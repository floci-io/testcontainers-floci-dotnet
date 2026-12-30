using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// Configuration for Floci's DynamoDB emulation.
/// </summary>
/// <remarks>
/// Apply via <see cref="FlociBuilder.WithDynamoDb(DynamoDbConfig)" />:
/// <code>
/// await using var floci = new FlociBuilder()
///     .WithDynamoDb(new DynamoDbConfig())
///     .Build();
/// </code>
/// </remarks>
[PublicAPI]
public sealed record DynamoDbConfig : FlociServiceConfig
{
    /// <summary>
    /// Gets the number of open shards per stream (native engine). Defaults to <c>1</c>.
    /// </summary>
    public int StreamShardCount { get; init; } = 1;

    /// <summary>
    /// Gets the seconds a stream shard of the native engine stays open before a child shard takes
    /// its keys; <c>0</c> keeps shards open. Defaults to <c>0</c>.
    /// </summary>
    public long StreamShardRolloverSeconds { get; init; } = 0L;

    /// <summary>
    /// Gets a value indicating whether stream shard iterators expire after 15 minutes, as on AWS.
    /// Defaults to <see langword="false" />.
    /// </summary>
    public bool StreamIteratorExpiryEnabled { get; init; } = false;

    /// <summary>
    /// Gets a value indicating whether stream records and shards are trimmed after 24 hours, as on
    /// AWS. Defaults to <see langword="false" />.
    /// </summary>
    public bool StreamRetentionEnabled { get; init; } = false;

    /// <summary>
    /// Gets the number of records kept per stream. Defaults to <c>1000</c>.
    /// </summary>
    public int StreamMaxRecords { get; init; } = 1000;

    /// <summary>
    /// Gets a value indicating whether the transaction conflicts DynamoDB reports under contention
    /// are emulated: busy items cancel overlapping transactions (native engine). Defaults to
    /// <see langword="false" />.
    /// </summary>
    public bool TransactionConflictsEnabled { get; init; } = false;

    /// <summary>
    /// Gets a value indicating whether attributes and map keys are shuffled where AWS does not
    /// keep their order (native engine). Defaults to <see langword="true" />.
    /// </summary>
    public bool RandomizeAttributeOrder { get; init; } = true;

    /// <inheritdoc />
    protected override string ServiceKey => "DYNAMODB";

    /// <inheritdoc />
    protected override void AddSettings(IDictionary<string, string> env, string prefix)
    {
        env[prefix + "STREAM_SHARD_COUNT"] = StreamShardCount.ToString(CultureInfo.InvariantCulture);
        env[prefix + "STREAM_SHARD_ROLLOVER_SECONDS"] = StreamShardRolloverSeconds.ToString(CultureInfo.InvariantCulture);
        env[prefix + "STREAM_ITERATOR_EXPIRY_ENABLED"] = StreamIteratorExpiryEnabled ? "true" : "false";
        env[prefix + "STREAM_RETENTION_ENABLED"] = StreamRetentionEnabled ? "true" : "false";
        env[prefix + "STREAM_MAX_RECORDS"] = StreamMaxRecords.ToString(CultureInfo.InvariantCulture);
        env[prefix + "TRANSACTION_CONFLICTS_ENABLED"] = TransactionConflictsEnabled ? "true" : "false";
        env[prefix + "RANDOMIZE_ATTRIBUTE_ORDER"] = RandomizeAttributeOrder ? "true" : "false";
    }
}
