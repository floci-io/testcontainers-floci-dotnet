using System.Collections.Generic;
using System.Threading.Tasks;
using Amazon.ElasticLoadBalancingV2;
using Amazon.ElasticLoadBalancingV2.Model;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class ElbV2ServiceTest : IAsyncLifetime
{
    private const int ListenerPort = 8085;

    private readonly FlociContainer _floci = new FlociBuilder(TestImages.Floci)
        .WithElbV2(new ElbV2Config { ListenerPorts = new[] { ListenerPort } })
        .Build();

    public Task InitializeAsync() => _floci.StartAsync();

    public Task DisposeAsync() => _floci.DisposeAsync().AsTask();

    private AmazonElasticLoadBalancingV2Client CreateClient()
    {
        return new AmazonElasticLoadBalancingV2Client(
            _floci.AccessKey,
            _floci.SecretKey,
            new AmazonElasticLoadBalancingV2Config
            {
                ServiceURL = _floci.GetEndpoint(),
                AuthenticationRegion = _floci.Region,
            });
    }

    [Fact]
    public async Task CreatesAndDescribesLoadBalancer()
    {
        using var elb = CreateClient();
        var name = "test-lb";

        // An Application Load Balancer needs subnets in two Availability Zones (floci/floci 2.6.0+).
        using var ec2 = new Amazon.EC2.AmazonEC2Client(
            _floci.AccessKey,
            _floci.SecretKey,
            new Amazon.EC2.AmazonEC2Config { ServiceURL = _floci.GetEndpoint(), AuthenticationRegion = _floci.Region });
        var vpc = (await ec2.CreateVpcAsync(new Amazon.EC2.Model.CreateVpcRequest { CidrBlock = "10.10.0.0/16" })).Vpc.VpcId;
        var subnets = new List<string>();
        foreach (var (cidr, zone) in new[] { ("10.10.1.0/24", "us-east-1a"), ("10.10.2.0/24", "us-east-1b") })
        {
            var subnet = await ec2.CreateSubnetAsync(new Amazon.EC2.Model.CreateSubnetRequest { VpcId = vpc, CidrBlock = cidr, AvailabilityZone = zone });
            subnets.Add(subnet.Subnet.SubnetId);
        }

        var created = await elb.CreateLoadBalancerAsync(new CreateLoadBalancerRequest
        {
            Name = name,
            Type = LoadBalancerTypeEnum.Application,
            Scheme = LoadBalancerSchemeEnum.InternetFacing,
            Subnets = subnets,
        });
        var arn = created.LoadBalancers[0].LoadBalancerArn;

        var described = await elb.DescribeLoadBalancersAsync(new DescribeLoadBalancersRequest
        {
            LoadBalancerArns = new List<string> { arn },
        });

        Assert.Contains(described.LoadBalancers, lb => lb.LoadBalancerName == name);
    }

    [Fact]
    public void ListenerPortIsBoundOneToOneOnTheHost()
    {
        // Floci returns endpoint=localhost:<listenerPort> literally, so the port must be published
        // 1:1 (host == container) rather than mapped to a random host port. If this fails with a
        // different host port, the FixedHostPorts wiring is wrong and ListenerPorts should instead
        // drive randomly-mapped exposed ports (matching the upstream Java behaviour).
        Assert.Equal(ListenerPort, _floci.GetMappedPublicPort(ListenerPort));
    }
}
