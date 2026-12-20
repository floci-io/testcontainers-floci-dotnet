using Xunit;

namespace Floci.Testcontainers.Oci.Tests;

public sealed class ServiceSettingsParityTest
{
    [Fact]
    public void PsqlDefaultsAndPublicBuilderSettingsMatchTheJavaContract()
    {
        var defaults = new PsqlConfig().BuildEnvironment();
        Assert.Equal("postgres:{major}-alpine", defaults["FLOCI_OCI_SERVICES_PSQL_IMAGE"]);
        Assert.Equal("15441", defaults["FLOCI_OCI_SERVICES_PSQL_MAX_PORT"]);
        Assert.Equal("120", defaults["FLOCI_OCI_SERVICES_PSQL_READY_TIMEOUT_SECONDS"]);
        var builder = new FlociOciBuilder("floci/floci-oci:latest")
            .WithFunctions(new OciFunctionsConfig { Enabled = false }).WithOke(new OkeConfig { Enabled = false })
            .WithPsql(new PsqlConfig { Image = "postgres:test", BasePort = 25432, PortsCount = 2, ReadyTimeoutSeconds = 75 });
        Assert.Equal("25433", builder.Environments["FLOCI_OCI_SERVICES_PSQL_MAX_PORT"]);
        Assert.Equal("postgres:test", builder.Environments["FLOCI_OCI_SERVICES_PSQL_IMAGE"]);
        Assert.Equal("75", builder.Environments["FLOCI_OCI_SERVICES_PSQL_READY_TIMEOUT_SECONDS"]);
        Assert.Equal(FlociHost.HostDockerSocket(), builder.DockerSocketMount());
        Assert.Null(builder.WithPsql(new PsqlConfig { Mock = true }).DockerSocketMount());
        Assert.Null(builder.WithEnvironment("FLOCI_OCI_SERVICES_PSQL_ENABLED", "false").DockerSocketMount());
        Assert.Single(new PsqlConfig { Enabled = false }.BuildEnvironment());
    }

    [Fact]
    public void FunctionsAndOkeSettingsUseInclusivePortRanges()
    {
        var env = new FlociOciBuilder("floci/floci-oci:latest")
            .WithFunctions(new OciFunctionsConfig { ServerImage = "fn:test", ServerBasePort = 18085, ServerPortsCount = 2, StartupTimeoutSeconds = 50 })
            .WithOke(new OkeConfig { DefaultImage = "k3s:test", ApiServerBasePort = 16443, ApiServerPortsCount = 3, KubeconfigAuth = OkeKubeconfigAuth.Token, EndpointMode = OkeEndpointMode.Network, ReadyTimeoutSeconds = 60 })
            .Environments;
        Assert.Equal("18086", env["FLOCI_OCI_SERVICES_FUNCTIONS_SERVER_MAX_PORT"]);
        Assert.Equal("fn:test", env["FLOCI_OCI_SERVICES_FUNCTIONS_SERVER_IMAGE"]);
        Assert.Equal("50", env["FLOCI_OCI_SERVICES_FUNCTIONS_STARTUP_TIMEOUT_SECONDS"]);
        Assert.Equal("16445", env["FLOCI_OCI_SERVICES_OKE_API_SERVER_MAX_PORT"]);
        Assert.Equal("k3s:test", env["FLOCI_OCI_SERVICES_OKE_DEFAULT_IMAGE"]);
        Assert.Equal("token", env["FLOCI_OCI_SERVICES_OKE_KUBECONFIG_AUTH"]);
        Assert.Equal("network", env["FLOCI_OCI_SERVICES_OKE_ENDPOINT_MODE"]);
        Assert.Equal("60", env["FLOCI_OCI_SERVICES_OKE_READY_TIMEOUT_SECONDS"]);
    }
}
