using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

/// <summary>
/// The control-plane contract and its fallback, against a stub server.
/// </summary>
public sealed class ControlPlaneTest
{
    private static readonly CloudDescriptor Aws = AwsCloud.Descriptor;

    // The other clouds' legacy paths, as their packages declare them (their descriptor tests check that).
    private static readonly CloudDescriptor Az = Cloud("az", 4577, new ControlPlanePaths("/_floci/health", null, "/_admin/reset", "/_floci/tls-cert"));

    private static readonly CloudDescriptor Gcp = Cloud(
        "gcp", 4588, new ControlPlanePaths("/_floci-gcp/health", "/_floci-gcp/init", "/_floci-gcp/state/reset", "/_floci-gcp/tls-cert"));

    private static readonly CloudDescriptor Oci = Cloud(
        "oci", 4599, new ControlPlanePaths("/_floci-oci/health", "/_floci-oci/init", "/_floci-oci/state/reset", null));

    private const string Pem = "-----BEGIN CERTIFICATE-----\nMIIB\n-----END CERTIFICATE-----\n";

    [Fact]
    public void DescribesTheAwsControlPlane()
    {
        Assert.Equal(new ControlPlanePaths("/_floci/health", "/_floci/init", "/_floci/state/reset", "/_floci/tls-cert"), Aws.ContractPaths);
        Assert.Equal(new ControlPlanePaths("/_floci/health", "/_floci/init", "/_floci/state/reset", "/_floci/ca.pem"), Aws.LegacyPaths);
    }

    [Fact]
    public async Task ANotFoundContractHealthSwitchesToTheLegacyPathsForGood()
    {
        using var server = new StubServer
        {
            ["GET /_floci-gcp/health"] = (200, "{\"status\":\"UP\"}"),
            ["POST /_floci-gcp/state/reset"] = (200, "{\"status\":\"OK\"}"),
            ["GET /_floci-gcp/tls-cert"] = (200, Pem),
        };
        var plane = new FlociControlPlane(Gcp);

        Assert.False(await plane.ProbeHealthAsync(server.Url));
        Assert.Equal(ControlPlaneMode.Legacy, plane.Mode);
        Assert.True(await plane.ProbeHealthAsync(server.Url));
        await plane.ResetAsync(server.Url);
        Assert.Equal(Pem, await plane.GetTlsCertificateAsync(server.Url, "hint"));

        // One contract request, the probe that found the old image; everything after went legacy.
        Assert.Equal(
            new[] { "GET /_floci/health", "GET /_floci-gcp/health", "POST /_floci-gcp/state/reset", "GET /_floci-gcp/tls-cert" },
            server.Requests);
    }

    [Fact]
    public async Task ANotFoundLegacyHealthKeepsWaitingOnTheLegacyPath()
    {
        using var server = new StubServer();
        var plane = new FlociControlPlane(Oci);

        Assert.False(await plane.ProbeHealthAsync(server.Url));
        Assert.False(await plane.ProbeHealthAsync(server.Url));
        Assert.False(await plane.ProbeHealthAsync(server.Url));

        Assert.Equal(ControlPlaneMode.Legacy, plane.Mode);
        Assert.Equal(new[] { "GET /_floci/health", "GET /_floci-oci/health", "GET /_floci-oci/health" }, server.Requests);
    }

    [Fact]
    public async Task AContractServerGetsNoLegacyRequest()
    {
        using var server = ContractServer("gcp");
        var plane = new FlociControlPlane(Gcp);

        Assert.True(await plane.ProbeHealthAsync(server.Url));
        await plane.ResetAsync(server.Url);
        await plane.ResetAsync(server.Url);
        Assert.Equal(Pem, await plane.GetTlsCertificateAsync(server.Url, "hint"));

        Assert.Equal(ControlPlaneMode.Contract, plane.Mode);
        Assert.All(server.Requests, request => Assert.Contains(" /_floci/", request));
    }

    [Fact]
    public async Task TheAzureLegacyResetAnswering204IsASuccess()
    {
        using var server = new StubServer
        {
            ["GET /_floci/health"] = (200, "{\"status\":\"UP\",\"cloud\":null}"),
            ["POST /_admin/reset"] = (204, string.Empty),
        };
        var plane = new FlociControlPlane(Az);

        Assert.True(await plane.ProbeHealthAsync(server.Url));
        Assert.Equal(ControlPlaneMode.Unknown, plane.Mode); // Azure health is the same path on both kinds of image.

        await plane.ResetAsync(server.Url);
        await plane.ResetAsync(server.Url);

        Assert.Equal(ControlPlaneMode.Legacy, plane.Mode);
        Assert.Equal(
            new[] { "GET /_floci/health", "POST /_floci/state/reset", "POST /_admin/reset", "POST /_admin/reset" },
            server.Requests);
    }

    [Fact]
    public async Task AzureOnAContractImageResetsOnTheContractPath()
    {
        using var server = ContractServer("az");
        var plane = new FlociControlPlane(Az);

        Assert.True(await plane.ProbeHealthAsync(server.Url));
        await plane.ResetAsync(server.Url);

        Assert.Equal(ControlPlaneMode.Contract, plane.Mode);
        Assert.DoesNotContain("POST /_admin/reset", server.Requests);
    }

    [Theory]
    [InlineData(503, "{\"status\":\"DOWN\",\"cloud\":\"gcp\",\"problems\":[\"pubsub\"]}")]
    [InlineData(401, "{\"code\":\"NotAuthenticated\"}")]
    [InlineData(500, "not json")]
    public async Task AnyAnswerButNotFoundMeansContractButNotReady(int status, string body)
    {
        using var server = new StubServer { ["GET /_floci/health"] = (status, body) };
        var plane = new FlociControlPlane(Gcp);

        Assert.False(await plane.ProbeHealthAsync(server.Url));
        Assert.False(await plane.ProbeHealthAsync(server.Url));

        Assert.Equal(ControlPlaneMode.Contract, plane.Mode);
        Assert.Equal(new[] { "GET /_floci/health", "GET /_floci/health" }, server.Requests);
    }

    [Fact]
    public async Task AForeign503SwitchesToLegacyWhenTheLegacyHealthAnswers()
    {
        using var server = new StubServer
        {
            ["GET /_floci/health"] = (503, "{\"error\":{\"code\":503,\"message\":\"Cloud Storage is disabled\"}}"),
            ["GET /_floci-gcp/health"] = (200, "{\"status\":\"UP\"}"),
        };
        var plane = new FlociControlPlane(Gcp);

        Assert.True(await plane.ProbeHealthAsync(server.Url));
        Assert.Equal(ControlPlaneMode.Legacy, plane.Mode);
        Assert.True(await plane.ProbeHealthAsync(server.Url));

        Assert.Equal(new[] { "GET /_floci/health", "GET /_floci-gcp/health", "GET /_floci-gcp/health" }, server.Requests);
    }

    [Fact]
    public async Task AForeign503WithNoLegacyHealthKeepsWaiting()
    {
        using var server = new StubServer { ["GET /_floci/health"] = (503, "Service Unavailable") };
        var oci = new FlociControlPlane(Oci);
        var az = new FlociControlPlane(Az);

        Assert.False(await oci.ProbeHealthAsync(server.Url));
        Assert.False(await az.ProbeHealthAsync(server.Url));

        Assert.Equal(ControlPlaneMode.Unknown, oci.Mode);
        Assert.Equal(ControlPlaneMode.Unknown, az.Mode);
        Assert.Equal(new[] { "GET /_floci/health", "GET /_floci-oci/health", "GET /_floci/health" }, server.Requests);
    }

    [Fact]
    public async Task AConnectionErrorDecidesNothing()
    {
        var plane = new FlociControlPlane(Gcp);

        Assert.False(await plane.ProbeHealthAsync("http://127.0.0.1:" + StubServer.FreePort()));

        Assert.Equal(ControlPlaneMode.Unknown, plane.Mode);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(503)]
    public async Task AnotherCloudOnThePortFailsClearly(int status)
    {
        using var server = new StubServer { ["GET /_floci/health"] = (status, "{\"status\":\"UP\",\"cloud\":\"az\"}") };
        var plane = new FlociControlPlane(Aws);

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => plane.ProbeHealthAsync(server.Url));

        Assert.Equal("port 4566 answered as floci-az, expected floci (aws).", failure.Message);
    }

    [Fact]
    public async Task TheExpectedCloudPasses()
    {
        using var server = ContractServer("aws");

        Assert.True(await new FlociControlPlane(Aws).ProbeHealthAsync(server.Url));
    }

    [Fact]
    public async Task AnAwsImageWithoutTlsCertFallsBackToCaPem()
    {
        using var server = new StubServer
        {
            ["GET /_floci/health"] = (200, "{\"status\":\"UP\"}"),
            ["GET /_floci/ca.pem"] = (200, Pem),
        };
        var plane = new FlociControlPlane(Aws);

        Assert.True(await plane.ProbeHealthAsync(server.Url));
        Assert.Equal(Pem, await plane.GetTlsCertificateAsync(server.Url, "hint"));
        Assert.Equal(Pem, await plane.GetTlsCertificateAsync(server.Url, "hint"));

        // The choice is kept for that path: the second call goes straight to ca.pem.
        Assert.Equal(new[] { "GET /_floci/health", "GET /_floci/tls-cert", "GET /_floci/ca.pem", "GET /_floci/ca.pem" }, server.Requests);
    }

    [Fact]
    public async Task AwsWithTlsOffFailsWithoutAskingTheEmulator()
    {
        using var server = new StubServer { ["GET /_floci/ca.pem"] = (200, Pem) };
        var plane = new FlociControlPlane(Aws);

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(
            () => plane.GetTlsCertificateAsync(server.Url, "Enable TLS.", tlsEnabled: false));

        Assert.Equal("TLS is not enabled. Enable TLS.", failure.Message);
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task AwsWithTlsOnFallsBackToCaPemOnAPreContractImage()
    {
        using var server = new StubServer { ["GET /_floci/ca.pem"] = (200, Pem) };
        var plane = new FlociControlPlane(Aws);

        Assert.Equal(Pem, await plane.GetTlsCertificateAsync(server.Url, "hint", tlsEnabled: true));
        Assert.Equal(new[] { "GET /_floci/tls-cert", "GET /_floci/ca.pem" }, server.Requests);
    }

    [Fact]
    public async Task AnAzureResetWhoseLegacyPathIsMissingTooDecidesNothing()
    {
        using var server = new StubServer { ["GET /_floci/health"] = (200, "{\"status\":\"UP\"}") };
        var plane = new FlociControlPlane(Az);

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => plane.ResetAsync(server.Url));

        Assert.Equal("State reset failed with HTTP 404 at /_floci/state/reset.", failure.Message);
        Assert.Equal(ControlPlaneMode.Unknown, plane.Mode);
        Assert.Equal(new[] { "POST /_floci/state/reset", "POST /_admin/reset" }, server.Requests);
    }

    [Fact]
    public async Task AContractImageWithTlsOffReportsTheCertificateAsNotAvailable()
    {
        using var server = ContractServer("gcp", tls: false);
        var plane = new FlociControlPlane(Gcp);
        Assert.True(await plane.ProbeHealthAsync(server.Url));

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => plane.GetTlsCertificateAsync(server.Url, "Enable TLS."));

        Assert.StartsWith("TLS certificate not available (HTTP 404)", failure.Message);
        Assert.EndsWith("Enable TLS.", failure.Message);
        Assert.DoesNotContain("GET /_floci-gcp/tls-cert", server.Requests);
    }

    [Fact]
    public async Task AnOciImageWithoutTheContractHasNoCertificate()
    {
        using var server = new StubServer { ["GET /_floci-oci/health"] = (200, "{\"status\":\"UP\"}") };
        var plane = new FlociControlPlane(Oci);
        Assert.False(await plane.ProbeHealthAsync(server.Url));
        Assert.True(await plane.ProbeHealthAsync(server.Url));

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => plane.GetTlsCertificateAsync(server.Url, "hint"));

        Assert.Contains("not available", failure.Message);
        Assert.DoesNotContain(server.Requests, request => request.Contains("tls-cert"));
    }

    [Fact]
    public async Task ResetDetectsTheImageItselfWhenTheReadinessWaitDidNot()
    {
        using var server = new StubServer { ["POST /_floci-gcp/state/reset"] = (200, "{\"status\":\"OK\"}") };

        await FlociHost.ResetAsync(Gcp, server.Url + "/");

        Assert.Equal(new[] { "GET /_floci/health", "POST /_floci-gcp/state/reset" }, server.Requests);
    }

    [Fact]
    public async Task AFailedResetSaysWhere()
    {
        using var server = new StubServer
        {
            ["GET /_floci/health"] = (200, "{\"status\":\"UP\"}"),
            ["POST /_floci/state/reset"] = (500, "boom"),
        };

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => FlociHost.ResetAsync(Gcp, server.Url));

        Assert.Equal("State reset failed with HTTP 500 at /_floci/state/reset.", failure.Message);
    }

    [Fact]
    public void TheOldDescriptorConstructorKeepsItsPathsAsTheLegacyOnes()
    {
#pragma warning disable CS0618 // The obsolete constructor is what is under test.
        var cloud = new CloudDescriptor("x", 1, "FLOCI_X_", "/_x/health", "/_x/reset", Array.Empty<SocketService>());
        Assert.Equal("/_x/health", cloud.HealthPath);
        Assert.Equal("/_x/reset", cloud.ResetPath);
        Assert.Null(new CloudDescriptor("x", 1, "FLOCI_X_", "/_x/health", null, Array.Empty<SocketService>()).ResetPath);
#pragma warning restore CS0618

        Assert.Equal(new ControlPlanePaths("/_x/health", null, "/_x/reset", null), cloud.LegacyPaths);
        Assert.Same(ControlPlanePaths.Contract, cloud.ContractPaths);
    }

    [Fact]
    public void TheFormerDescriptorApiStillCompilesAndBehaves()
    {
#pragma warning disable CS0618 // The former API is what is under test.
        // Named arguments of the former primary constructor.
        var cloud = new CloudDescriptor(
            Name: "x",
            Port: 1,
            EnvPrefix: "FLOCI_X_",
            HealthPath: "/_x/health",
            ResetPath: "/_x/reset",
            SocketServices: Array.Empty<SocketService>());

        // Six-value deconstruction.
        var (name, port, prefix, health, reset, services) = cloud;
        Assert.Equal(("x", (ushort)1, "FLOCI_X_", "/_x/health", "/_x/reset"), (name, port, prefix, health, reset));
        Assert.Empty(services);

        // with expressions on the former path properties.
        var moved = cloud with { HealthPath = "/_y/health", ResetPath = null };
        Assert.Equal(new ControlPlanePaths("/_y/health", null, null, null), moved.LegacyPaths);
        Assert.Equal("/_y/health", moved.HealthPath);
        Assert.Null(moved.ResetPath);
#pragma warning restore CS0618

        Assert.Equal(new ControlPlanePaths("/_x/health", null, "/_x/reset", null), cloud.LegacyPaths);
        Assert.Equal(cloud, new CloudDescriptor("x", 1, "FLOCI_X_", cloud.LegacyPaths, cloud.SocketServices));
    }

    [Fact]
    public async Task AnImageWithNeitherResetIsNotSupported()
    {
#pragma warning disable CS0618 // A descriptor built the former way, with no reset path.
        var cloud = new CloudDescriptor("x", 1, "FLOCI_X_", "/_floci/health", null, Array.Empty<SocketService>());
#pragma warning restore CS0618
        using var server = new StubServer { ["GET /_floci/health"] = (200, "{\"status\":\"UP\"}") };

        var failure = await Assert.ThrowsAsync<NotSupportedException>(() => FlociHost.ResetAsync(cloud, server.Url));

        Assert.Contains("no state reset", failure.Message);
        Assert.Equal(new[] { "POST /_floci/state/reset" }, server.Requests);
    }

    [Fact]
    public async Task ALegacyImageWithNoResetPathIsNotSupported()
    {
        using var server = new StubServer { ["GET /_floci-oci/health"] = (200, "{\"status\":\"UP\"}") };
        var plane = new FlociControlPlane(Cloud("oci", 4599, new ControlPlanePaths("/_floci-oci/health", null, null, null)));

        await Assert.ThrowsAsync<NotSupportedException>(() => plane.ResetAsync(server.Url));

        Assert.Equal(ControlPlaneMode.Legacy, plane.Mode);
        Assert.DoesNotContain(server.Requests, request => request.StartsWith("POST", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("aws")]
    [InlineData("az")]
    [InlineData("gcp")]
    [InlineData("oci")]
    public async Task ReadinessWaitsForCompletedReady(string cloud)
    {
        using var server = ContractServer(cloud);
        server["GET /_floci/init"] = (200, "{\"completed\":{\"ready\":false}}");
        var descriptor = cloud switch { "aws" => Aws, "az" => Az, "gcp" => Gcp, _ => Oci };
        var plane = new FlociControlPlane(descriptor);
        Assert.False(await plane.ProbeReadyAsync(server.Url));
        server["GET /_floci/init"] = (200, "{\"completed\":{\"ready\":true}}");
        Assert.True(await plane.ProbeReadyAsync(server.Url));
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{}")]
    [InlineData("{\"ready\":true}")]
    [InlineData("{\"completed\":{\"ready\":\"true\"}}")]
    [InlineData("{\"completed\":{\"ready\":1}}")]
    [InlineData("{\"scripts\":{\"ready\":true}}")]
    public async Task ReadinessRejectsMalformedOrUnrelatedReady(string body)
    {
        using var server = ContractServer("gcp");
        server["GET /_floci/init"] = (200, body);
        Assert.False(await new FlociControlPlane(Gcp).ProbeReadyAsync(server.Url));
        Assert.DoesNotContain("GET /_floci-gcp/init", server.Requests);
    }

    [Theory]
    [InlineData(401)]
    [InlineData(404)]
    [InlineData(500)]
    public async Task ReadinessDoesNotDowngradeCurrentInitErrors(int status)
    {
        using var server = ContractServer("oci");
        server["GET /_floci/init"] = (status, "{\"completed\":{\"ready\":true}}");
        Assert.False(await new FlociControlPlane(Oci).ProbeReadyAsync(server.Url));
        Assert.DoesNotContain("GET /_floci-oci/init", server.Requests);
    }

    [Fact]
    public async Task ReadinessKeepsOldAzureWithoutInitWorking()
    {
        using var server = ContractServer("az");
        server["GET /_floci/health"] = (200, "{\"status\":\"UP\",\"version\":\"0.17.0\"}");
        var plane = new FlociControlPlane(Az);
        Assert.True(await plane.ProbeReadyAsync(server.Url));
        Assert.True(await plane.ProbeReadyAsync(server.Url));
        Assert.Equal(new[] { "GET /_floci/health", "GET /_floci/init", "GET /_floci/health", "GET /_floci/init" }, server.Requests);
    }

    [Theory]
    [InlineData("0.18.0")]
    [InlineData("0.20.0")]
    [InlineData("dev")]
    [InlineData("")]
    public async Task AzureInitNotFoundWithoutLegacyEvidenceKeepsWaiting(string version)
    {
        using var server = ContractServer("az");
        server["GET /_floci/health"] = (200, "{\"status\":\"UP\",\"version\":\"" + version + "\"}");
        var plane = new FlociControlPlane(Az);
        Assert.False(await plane.ProbeReadyAsync(server.Url));
        server["GET /_floci/init"] = (200, "{\"completed\":{\"ready\":true}}");
        Assert.True(await plane.ProbeReadyAsync(server.Url));
    }

    [Fact]
    public async Task KnownContractAzureCannotSkipMissingInit()
    {
        using var server = ContractServer("az");
        server["GET /_floci/health"] = (200, "{\"status\":\"UP\",\"version\":\"0.17.0\"}");
        var plane = new FlociControlPlane(Az);
        await plane.ResetAsync(server.Url);
        Assert.Equal(ControlPlaneMode.Contract, plane.Mode);
        Assert.False(await plane.ProbeReadyAsync(server.Url));
        Assert.False(await plane.ProbeReadyAsync(server.Url));
    }

    private static CloudDescriptor Cloud(string name, ushort port, ControlPlanePaths legacy) =>
        new(name, port, "FLOCI_X_", legacy, Array.Empty<SocketService>());

    /// <summary>A server that speaks the contract only.</summary>
    private static StubServer ContractServer(string cloud, bool tls = true)
    {
        var server = new StubServer
        {
            ["GET /_floci/health"] = (200, "{\"status\":\"UP\",\"cloud\":\"" + cloud + "\"}"),
            ["POST /_floci/state/reset"] = (200, "{\"status\":\"OK\"}"),
        };
        if (tls)
        {
            server["GET /_floci/tls-cert"] = (200, Pem);
        }

        return server;
    }

    /// <summary>
    /// An HTTP server on a loopback port that answers <c>METHOD /path</c> from a table, 404 with a
    /// JSON body otherwise, and records every request.
    /// </summary>
    private sealed class StubServer : IDisposable
    {
        private readonly ConcurrentDictionary<string, (int Status, string Body)> _routes = new();

        private readonly ConcurrentQueue<string> _requests = new();

        private readonly HttpListener _listener = new();

        public StubServer()
        {
            var port = FreePort();
            Url = "http://127.0.0.1:" + port;
            _listener.Prefixes.Add(Url + "/");
            _listener.Start();
            _ = Task.Run(ServeAsync);
        }

        public string Url { get; }

        public string[] Requests => _requests.ToArray();

        public (int Status, string Body) this[string route]
        {
            get => _routes[route];
            set => _routes[route] = value;
        }

        public static int FreePort()
        {
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            var port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();
            return port;
        }

        public void Dispose() => _listener.Close();

        private async Task ServeAsync()
        {
            while (_listener.IsListening)
            {
                HttpListenerContext context;
                try
                {
                    context = await _listener.GetContextAsync();
                }
                catch (Exception exception) when (exception is HttpListenerException or ObjectDisposedException or InvalidOperationException)
                {
                    return;
                }

                var route = context.Request.HttpMethod + " " + context.Request.Url!.AbsolutePath;
                _requests.Enqueue(route);
                var (status, body) = _routes.TryGetValue(route, out var answer)
                    ? answer
                    : (404, "{\"error\":{\"code\":404,\"message\":\"The specified bucket does not exist.\"}}");
                context.Response.StatusCode = status;
                if (status != 204)
                {
                    var bytes = Encoding.UTF8.GetBytes(body);
                    await context.Response.OutputStream.WriteAsync(bytes);
                }

                context.Response.Close();
            }
        }
    }
}
