using System;
using Floci.Testcontainers.Core;
using JetBrains.Annotations;

namespace Floci.Testcontainers.Aws;

/// <summary>
/// The AWS emulator (<c>floci/floci</c>) as a <see cref="CloudDescriptor" />.
/// </summary>
[PublicAPI]
public static class AwsCloud
{
    /// <summary>
    /// Gets the AWS emulator's descriptor. Its socket services are the configs that override
    /// <c>RequiresDockerAccess</c>; a unit test keeps the two in step.
    /// </summary>
    public static CloudDescriptor Descriptor { get; } = new(
        Name: "aws",
        Port: 4566,
        EnvPrefix: "FLOCI_",
        // Before the contract (2.6.0) the TLS trust anchor was only at /_floci/ca.pem.
        LegacyPaths: new ControlPlanePaths("/_floci/health", "/_floci/init", "/_floci/state/reset", "/_floci/ca.pem"),
        SocketServices: new[]
        {
            new SocketService("AMAZONMQ", Mockable: true),
            new SocketService("DOCDB", Mockable: true),
            new SocketService("DSQL", Mockable: true) { Condition = setting => !string.Equals(setting("BACKEND"), "external", StringComparison.OrdinalIgnoreCase) },
            new SocketService("KINESIS_ANALYTICS", Mockable: true),
            new SocketService("MEMORYDB", Mockable: true),
            new SocketService("MWAA", Mockable: true),
            new SocketService("TIMESTREAM_INFLUXDB", Mockable: true),
            new SocketService("CODEARTIFACT"),
            new SocketService("REDSHIFT"),
            new SocketService("SAGEMAKER"),
            new SocketService("VERIFIEDPERMISSIONS") { Condition = setting => String.IsNullOrEmpty(setting("CEDAR_URL")) },
            new SocketService("BATCH", ModeSetting: "RUNNER_MODE", InProcessMode: "immediate"),
            new SocketService("CODEBUILD"),
            new SocketService("EC2", Mockable: true),
            new SocketService("ECR"),
            new SocketService("ECS", Mockable: true),
            new SocketService("EKS", Mockable: true),
            new SocketService("ELASTICACHE"),
            new SocketService("EMR") { Condition = setting => string.Equals(setting("RUNNER_MODE"), "docker", StringComparison.OrdinalIgnoreCase) },
            new SocketService("EMRSERVERLESS") { Condition = setting => string.Equals(setting("RUNNER_MODE"), "docker", StringComparison.OrdinalIgnoreCase) },
            new SocketService("EMRCONTAINERS") { Condition = setting => string.Equals(setting("RUNNER_MODE"), "docker", StringComparison.OrdinalIgnoreCase) },
            new SocketService("GLUE") { Condition = setting => string.Equals(setting("RUNNER_MODE"), "docker", StringComparison.OrdinalIgnoreCase) },
            new SocketService("LAMBDA"),
            new SocketService("MSK", Mockable: true),
            new SocketService("NEPTUNE"),
            new SocketService("OPENSEARCH", Mockable: true),
            new SocketService("RDS", Mockable: true),
        });
}
