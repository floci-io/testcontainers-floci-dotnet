using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Consumer;
using Azure.Messaging.EventHubs.Producer;
using Floci.Testcontainers.Az;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class MessagingServiceTest
{
    private static FlociAzContainer ServiceBusContainer() => new FlociAzBuilder(TestImages.FlociAz)
        .WithEventHub(new EventHubConfig { Enabled = false })
        .WithServiceBus(new ServiceBusConfig { Mocked = false, AmqpPort = 0, AmqpTlsPort = 0 })
        .Build();

    [Fact]
    public async Task ServiceBusHelpersWorkForParallelContainersWithTheSameNamespace()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        await using var first = ServiceBusContainer();
        await using var second = ServiceBusContainer();
        await Task.WhenAll(first.StartAsync(cts.Token), second.StartAsync(cts.Token));
        using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
        const string ns = "orders";
        try
        {
            await CreateAsync(http, first, "servicebus/namespaces/" + ns, cts.Token);
            await CreateAsync(http, second, "servicebus/namespaces/" + ns, cts.Token);
            var a = await first.GetServiceBusConnectionStringAsync(ns, cts.Token);
            var b = await second.GetServiceBusConnectionStringAsync(ns, cts.Token);
            Assert.NotEqual(a, b);
            await Task.WhenAll(ServiceBusRoundTrip(http, first, a, cts.Token), ServiceBusRoundTrip(http, second, b, cts.Token));
        }
        finally
        {
            await DeleteAsync(http, first, "servicebus/namespaces/" + ns);
            await DeleteAsync(http, second, "servicebus/namespaces/" + ns);
        }
    }

    [Fact]
    public async Task EventHubHelperSupportsSdkPublishAndConsume()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        await using var container = new FlociAzBuilder(TestImages.FlociAz)
            .WithServiceBus(new ServiceBusConfig { Enabled = false })
            .WithEventHub(new EventHubConfig { AmqpPort = 0, AmqpTlsPort = 0 })
            .WithEnvironment("FLOCI_AZ_SERVICES_EVENT_HUB_DEFAULT_NAMESPACE", "events")
            .WithEnvironment("FLOCI_AZ_SERVICES_EVENT_HUB_ENTITIES", "orders:1").Build();
        await container.StartAsync(cts.Token);
        using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
        const string ns = "events";
        try
        {
            await CreateAsync(http, container, "eventhub/namespaces/" + ns, cts.Token);
            var connection = await container.GetEventHubConnectionStringAsync(ns, cts.Token);
            await using var producer = new EventHubProducerClient(connection, "orders");
            using var batch = await producer.CreateBatchAsync(new CreateBatchOptions { PartitionId = "0" }, cts.Token);
            Assert.True(batch.TryAdd(new EventData("hello-event")));
            await producer.SendAsync(batch, cts.Token);
            await using var consumer = new EventHubConsumerClient("$Default", connection, "orders");
            await foreach (var received in consumer.ReadEventsFromPartitionAsync("0", EventPosition.Earliest,
                new ReadEventOptions { MaximumWaitTime = TimeSpan.FromSeconds(15) }, cts.Token))
            {
                Assert.NotNull(received.Data);
                Assert.Equal("hello-event", received.Data.EventBody.ToString());
                return;
            }

            Assert.Fail("No event was delivered.");
        }
        finally
        {
            await DeleteAsync(http, container, "eventhub/namespaces/" + ns);
        }
    }

    private static async Task ServiceBusRoundTrip(HttpClient http, FlociAzContainer container, string connection, CancellationToken ct)
    {
        await CreateAsync(http, container, "servicebus/orders/queues/messages", ct);
        await using var client = new ServiceBusClient(connection);
        await using var sender = client.CreateSender("messages");
        await sender.SendMessageAsync(new ServiceBusMessage("hello-servicebus"), ct);
        await using var receiver = client.CreateReceiver("messages");
        var message = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(15), ct);
        Assert.NotNull(message);
        Assert.Equal("hello-servicebus", message.Body.ToString());
        await receiver.CompleteMessageAsync(message, ct);
    }

    private static async Task CreateAsync(HttpClient http, FlociAzContainer container, string path, CancellationToken ct)
    {
        using var body = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        using var response = await http.PutAsync(container.GetEndpoint() + "/" + container.AccountName + "-" + path, body, ct);
        response.EnsureSuccessStatusCode();
    }

    private static async Task DeleteAsync(HttpClient http, FlociAzContainer container, string path)
    {
        using var response = await http.DeleteAsync(container.GetEndpoint() + "/" + container.AccountName + "-" + path);
        response.EnsureSuccessStatusCode();
    }
}
