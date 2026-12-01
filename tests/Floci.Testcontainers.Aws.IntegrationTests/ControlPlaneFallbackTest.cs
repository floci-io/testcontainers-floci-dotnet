using System.Collections.Generic;
using System.Threading.Tasks;
using Amazon.SQS;
using Amazon.SQS.Model;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

/// <summary>
/// The control plane on both kinds of image: the module calls the
/// <c>/_floci</c> contract and falls back to the legacy paths on an image that predates it.
/// </summary>
public sealed class ControlPlaneFallbackTest
{
    [Fact]
    public async Task APreContractImageStartsResetsAndHandsOutItsCertificate()
    {
        await using var floci = new FlociBuilder(TestImages.FlociPreContract)
            .WithEnvironment("FLOCI_TLS_ENABLED", "true")
            .WithEnvironment("FLOCI_TLS_AWS_HTTPS_PORT", "0")
            .Build();
        await floci.StartAsync();

        using var sqs = new AmazonSQSClient(
            floci.AccessKey,
            floci.SecretKey,
            new AmazonSQSConfig { ServiceURL = floci.GetEndpoint(), AuthenticationRegion = floci.Region });
        await sqs.CreateQueueAsync(new CreateQueueRequest { QueueName = "reset-me" });

        await floci.ResetAsync();

        var queues = await sqs.ListQueuesAsync(new ListQueuesRequest());
        Assert.Empty(queues.QueueUrls ?? new List<string>());

        // No /_floci/tls-cert before 2.6.0: the certificate comes from /_floci/ca.pem.
        Assert.Contains("BEGIN CERTIFICATE", await floci.GetTlsCertificateAsync());
    }

    [Fact]
    public async Task AContractImageHandsOutItsCertificate()
    {
        await using var floci = new FlociBuilder(TestImages.Floci)
            .WithEnvironment("FLOCI_TLS_ENABLED", "true")
            .WithEnvironment("FLOCI_TLS_AWS_HTTPS_PORT", "0")
            .Build();
        await floci.StartAsync();

        Assert.Contains("BEGIN CERTIFICATE", await floci.GetTlsCertificateAsync());
    }
}
