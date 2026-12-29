using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.EC2;
using Amazon.EC2.Model;
using Amazon.StepFunctions;
using Amazon.StepFunctions.Model;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class BehavioralSettingsServiceTest
{
    [Fact]
    public async Task Ec2LoadsTheCopiedCatalogAndReportsItsImages()
    {
        const string catalog = """
            defaultDockerImage: alpine:3.21
            images:
              - imageId: ami-0a1234567890abcd1
                dockerImage: alpine:3.21
                name: parity-catalog-image
                description: Local behavioral parity image
                creationDate: "2026-12-20T00:00:00.000Z"
                architecture: x86_64
                ownerId: "000000000000"
            """;
        await using var floci = AwsTestBuilders.DisableAll(new FlociBuilder(TestImages.Floci))
            .WithEc2(new Ec2Config { Mock = true, ImageCatalog = catalog, AppPortRangeStart = 31090, AppPortsCount = 2 })
            .Build();
        await floci.StartAsync();
        using var ec2 = new AmazonEC2Client(floci.AccessKey, floci.SecretKey, new AmazonEC2Config { ServiceURL = floci.GetEndpoint(), AuthenticationRegion = floci.Region });
        var response = await ec2.DescribeImagesAsync(new DescribeImagesRequest { ImageIds = new() { "ami-0a1234567890abcd1" } });
        var image = Assert.Single(response.Images);
        Assert.Equal("parity-catalog-image", image.Name);
        Assert.Equal(catalog, Encoding.UTF8.GetString(await floci.ReadFileAsync("/tmp/floci-ec2-image-catalog.yaml")));
    }

    [Fact]
    public async Task StepFunctionsExecutesTheCopiedMockTestCase()
    {
        var name = "parity-" + Guid.NewGuid().ToString("N");
        var mock = "{\"StateMachines\":{\"" + name + "\":{\"TestCases\":{\"Case\":{\"Call API\":\"Response\"}}}},\"MockedResponses\":{\"Response\":{\"0\":{\"Return\":{\"marker\":\"copied-mock\"}}}}}";
        await using var floci = AwsTestBuilders.DisableAll(new FlociBuilder(TestImages.Floci))
            .WithStepFunctions(new StepFunctionsConfig { MockConfig = mock, MaxWaitSeconds = 2, AllowPlaintextHttp = false })
            .Build();
        await floci.StartAsync();
        using var client = new AmazonStepFunctionsClient(floci.AccessKey, floci.SecretKey, new AmazonStepFunctionsConfig { ServiceURL = floci.GetEndpoint(), AuthenticationRegion = floci.Region });
        var created = await client.CreateStateMachineAsync(new CreateStateMachineRequest
        {
            Name = name, RoleArn = "arn:aws:iam::000000000000:role/parity",
            Definition = "{\"StartAt\":\"Call API\",\"States\":{\"Call API\":{\"Type\":\"Task\",\"Resource\":\"arn:aws:states:::unsupported:invoke\",\"End\":true}}}",
        });
        try
        {
            var started = await client.StartExecutionAsync(new StartExecutionRequest { StateMachineArn = created.StateMachineArn + "#Case", Input = "{}" });
            DescribeExecutionResponse? result = null;
            for (var attempt = 0; attempt < 50; attempt++)
            {
                result = await client.DescribeExecutionAsync(new DescribeExecutionRequest { ExecutionArn = started.ExecutionArn });
                if (result.Status != ExecutionStatus.RUNNING) { break; }
                await Task.Delay(100);
            }
            Assert.NotNull(result);
            Assert.Equal(ExecutionStatus.SUCCEEDED, result!.Status);
            Assert.Contains("copied-mock", result.Output);
            Assert.Equal(mock, Encoding.UTF8.GetString(await floci.ReadFileAsync("/tmp/floci-sfn-mock-config.json")));
        }
        finally { await client.DeleteStateMachineAsync(new DeleteStateMachineRequest { StateMachineArn = created.StateMachineArn }); }
    }
}
