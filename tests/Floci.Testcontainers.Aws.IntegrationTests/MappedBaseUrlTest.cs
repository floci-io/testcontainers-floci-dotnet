using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Amazon.EC2.Model;
using Amazon.EC2;
using Amazon.ElasticMapReduce.Model;
using Amazon.ElasticMapReduce;
using Amazon.SQS.Model;
using Amazon.SQS;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class MappedBaseUrlTest
{
    [Fact]
    public async Task QueueUrlUsesCurrentMappedEndpointAcrossRestarts()
    {
        await using var container = new FlociBuilder(TestImages.Floci).Build();
        for (var start = 0; start < 2; start++)
        {
            await container.StartAsync();
            using var sqs = new AmazonSQSClient(container.AccessKey, container.SecretKey, new AmazonSQSConfig
            {
                ServiceURL = container.GetEndpoint(),
                AuthenticationRegion = container.Region,
            });
            var queue = await sqs.CreateQueueAsync(new CreateQueueRequest { QueueName = "mapped-" + start });
            Assert.Equal(new Uri(container.GetEndpoint()).Authority, new Uri(queue.QueueUrl).Authority);
            await container.StopAsync();
        }
    }

    [Fact]
    public async Task PreservesFinalEnvironmentAndCallerCallback()
    {
        var callbackRan = false;
        await using var container = new FlociBuilder(TestImages.Floci)
            .WithCreateParameterModifier(parameters =>
                parameters.Env = parameters.Env.Concat(new[] { "FLOCI_BASE_URL=http://caller.example:4566" }).ToArray())
            .WithStartupCallback(async (started, _) =>
            {
                // A caller callback is retained even when explicit configuration bypasses injection.
                var result = await started.ExecAsync(new[] { "/bin/sh", "-c", "echo callback" });
                Assert.Equal(0, result.ExitCode);
                callbackRan = true;
            })
            .Build();
        await container.StartAsync();
        Assert.True(callbackRan);
        using var sqs = new AmazonSQSClient(container.AccessKey, container.SecretKey, new AmazonSQSConfig
        {
            ServiceURL = container.GetEndpoint(), AuthenticationRegion = container.Region,
        });
        var queue = await sqs.CreateQueueAsync(new CreateQueueRequest { QueueName = "custom" });
        Assert.StartsWith("http://caller.example:4566/", queue.QueueUrl);
    }

    [Fact]
    public async Task EmrStudioAdvertisesMappedEndpoint()
    {
        await using var container = new FlociBuilder(TestImages.Floci).Build();
        await container.StartAsync();
        using var emr = new AmazonElasticMapReduceClient(container.AccessKey, container.SecretKey,
            new AmazonElasticMapReduceConfig { ServiceURL = container.GetEndpoint(), AuthenticationRegion = container.Region });
        using var ec2 = new AmazonEC2Client(container.AccessKey, container.SecretKey,
            new AmazonEC2Config { ServiceURL = container.GetEndpoint(), AuthenticationRegion = container.Region });
        var vpc = (await ec2.CreateVpcAsync(new CreateVpcRequest { CidrBlock = "10.42.0.0/16" })).Vpc.VpcId;
        var subnet = (await ec2.CreateSubnetAsync(new CreateSubnetRequest { VpcId = vpc, CidrBlock = "10.42.1.0/24" })).Subnet.SubnetId;
        var group = (await ec2.CreateSecurityGroupAsync(new CreateSecurityGroupRequest { VpcId = vpc, GroupName = "studio", Description = "studio" })).GroupId;
        var studio = await emr.CreateStudioAsync(new CreateStudioRequest
        {
            Name = "mapped-studio", AuthMode = "IAM", VpcId = vpc,
            SubnetIds = new List<string> { subnet },
            ServiceRole = "arn:aws:iam::000000000000:role/studio",
            WorkspaceSecurityGroupId = group, EngineSecurityGroupId = group,
            DefaultS3Location = "s3://studio/",
        });
        Assert.Equal(new Uri(container.GetEndpoint()).Authority, new Uri(studio.Url).Authority);
        await emr.DeleteStudioAsync(new DeleteStudioRequest { StudioId = studio.StudioId });
        await ec2.DeleteSecurityGroupAsync(new DeleteSecurityGroupRequest { GroupId = group });
        await ec2.DeleteSubnetAsync(new DeleteSubnetRequest { SubnetId = subnet });
        await ec2.DeleteVpcAsync(new DeleteVpcRequest { VpcId = vpc });
    }

    [Fact]
    public async Task ReleasesStartupScriptBeforeCallerCallback()
    {
        var callbackRan = false;
        await using var container = new FlociBuilder(TestImages.Floci)
            .WithStartupCallback(async (started, _) =>
            {
                var result = await started.ExecAsync(new[] { "/bin/sh", "-c", "cat /tmp/testcontainers-floci-start.sh" });
                Assert.Equal(0, result.ExitCode);
                Assert.Contains("export FLOCI_BASE_URL=", result.Stdout);
                callbackRan = true;
            }).Build();
        await container.StartAsync();
        Assert.True(callbackRan);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PreservesExplicitlyClearedEntrypointWithReplacementCommand(bool emptySentinel)
    {
        using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var container = new FlociBuilder(TestImages.Floci)
            .WithCreateParameterModifier(parameters =>
                parameters.Entrypoint = emptySentinel ? new[] { string.Empty } : Array.Empty<string>())
            .WithCommand("/bin/sh", "-c", "echo cleared-entrypoint-ran; exec sleep 60")
            .WithWaitStrategy(DotNet.Testcontainers.Builders.Wait.ForUnixContainer().UntilMessageIsLogged("cleared-entrypoint-ran"))
            .Build();
        await container.StartAsync(cts.Token);
    }

    [Fact]
    public async Task HostnameOptOutKeepsTheCallerContainerNetworkAddress()
    {
        await using var container = new FlociBuilder(TestImages.Floci)
            .WithEnvironment("FLOCI_HOSTNAME", "sibling.example").Build();
        await container.StartAsync();
        using var sqs = new AmazonSQSClient(container.AccessKey, container.SecretKey, new AmazonSQSConfig
        {
            ServiceURL = container.GetEndpoint(), AuthenticationRegion = container.Region,
        });
        var queue = await sqs.CreateQueueAsync(new CreateQueueRequest { QueueName = "sibling-address" });
        Assert.Equal("sibling.example:4566", new Uri(queue.QueueUrl).Authority);
    }
}
