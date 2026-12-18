using System.Text;
using System.Threading.Tasks;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using Floci.Testcontainers.Oci;
using Xunit;

namespace Floci.Testcontainers.Oci.Tests;

public sealed class HookReadinessTest
{
    [Fact]
    public async Task StartWaitsForTheReadyHook()
    {
        const string script = "#!/bin/sh\nset -eu\nsleep 2\ntouch /tmp/testcontainers-ready-hook-completed\n";
        await using var container = new FlociOciBuilder(TestImages.FlociOci)
            .WithResourceMapping(Encoding.UTF8.GetBytes(script), FilePath.Of("/etc/floci-oci/init/ready.d/01-delayed.sh"), fileMode: Unix.FileMode755)
            .Build();
        await container.StartAsync();
        var result = await container.ExecAsync(new[] { "test", "-f", "/tmp/testcontainers-ready-hook-completed" });
        Assert.Equal(0, result.ExitCode);
    }
}
