using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Floci.Testcontainers.Az;
using Xunit;

namespace Floci.Testcontainers.Az.Tests;

public sealed class MessagingTest
{
    [Theory]
    [InlineData("localhost", "sb://localhost:32768")]
    [InlineData("remote.example", "sb://remote.example:32768")]
    [InlineData("::1", "sb://[::1]:32768")]
    public void UsesPublishedPortAndTestcontainersHost(string host, string endpoint)
    {
        using var json = JsonDocument.Parse("{\"mocked\":false,\"amqpPort\":5672,\"amqpHostPort\":32768}");
        var connection = FlociMessaging.ConnectionString(json.RootElement, host, "servicebus", "orders");
        Assert.StartsWith("Endpoint=" + endpoint + ";", connection);
        Assert.EndsWith("SharedAccessKey=devkey;UseDevelopmentEmulator=true;", connection);
    }

    [Theory]
    [InlineData("{\"mocked\":true,\"amqpHostPort\":32768}", "mocked")]
    [InlineData("{\"amqpHostPort\":0}", "published AMQP port")]
    [InlineData("{\"amqpHostPort\":-1}", "published AMQP port")]
    [InlineData("{\"amqpHostPort\":65536}", "published AMQP port")]
    [InlineData("{}", "published AMQP port")]
    [InlineData("{\"amqpHostPort\":\"not-a-port\"}", "published AMQP port")]
    public void ExplainsMockedNotReadyAndOldImageCases(string metadata, string expected)
    {
        using var json = JsonDocument.Parse(metadata);
        var error = Assert.Throws<InvalidOperationException>(() =>
            FlociMessaging.ConnectionString(json.RootElement, "host", "eventhub", "orders"));
        Assert.Contains(expected, error.Message);
    }

    [Fact]
    public async Task ReportsMissingNamespaceWithoutReturningAnotherNamespace()
    {
        using var http = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.NotFound)));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => FlociMessaging.ConnectionStringAsync(
            "http://localhost:45678", "localhost", "account", "eventhub", "missing", CancellationToken.None, http));
        Assert.Contains("missing", error.Message);
    }

    [Fact]
    public async Task EscapesNamespaceAndReadsFreshMetadataEveryCall()
    {
        var port = 32000;
        using var http = new HttpClient(new Handler(request =>
        {
            Assert.EndsWith("/account-servicebus/namespaces/orders%20east", request.RequestUri!.AbsoluteUri);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"amqpHostPort\":" + port++ + "}"),
            };
        }));
        var first = await FlociMessaging.ConnectionStringAsync("http://localhost:45678", "remote", "account", "servicebus", "orders east", CancellationToken.None, http);
        var second = await FlociMessaging.ConnectionStringAsync("http://localhost:45678", "remote", "account", "servicebus", "orders east", CancellationToken.None, http);
        Assert.Contains(":32000;", first);
        Assert.Contains(":32001;", second);
    }

    [Fact]
    public async Task PropagatesCallerCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        using var http = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => FlociMessaging.ConnectionStringAsync(
            "http://localhost:45678", "localhost", "account", "servicebus", "orders", cts.Token, http));
    }

    [Fact]
    public void PortConfigsMatchJavaAndAllowExplicitDynamicPorts()
    {
        Assert.Equal("5673", new ServiceBusConfig().BuildEnvironment()["FLOCI_AZ_SERVICES_SERVICE_BUS_AMQP_PORT"]);
        Assert.Equal("5674", new ServiceBusConfig().BuildEnvironment()["FLOCI_AZ_SERVICES_SERVICE_BUS_AMQP_TLS_PORT"]);
        Assert.Equal("5672", new EventHubConfig().BuildEnvironment()["FLOCI_AZ_SERVICES_EVENT_HUB_AMQP_PORT"]);
        Assert.Equal("5671", new EventHubConfig().BuildEnvironment()["FLOCI_AZ_SERVICES_EVENT_HUB_AMQP_TLS_PORT"]);
        var config = new ServiceBusConfig { AmqpPort = 0, AmqpTlsPort = 0 };
        Assert.Equal("0", config.BuildEnvironment()["FLOCI_AZ_SERVICES_SERVICE_BUS_AMQP_PORT"]);
        Assert.Single((config with { Enabled = false }).BuildEnvironment());
    }

    private sealed class Handler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _response;
        internal Handler(Func<HttpRequestMessage, HttpResponseMessage> response) => _response = response;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(_response(request));
        }
    }
}
