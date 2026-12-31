using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Amazon.EMRContainers;
using Amazon.EMRContainers.Model;
using Floci.Testcontainers.Aws;
using Xunit;

namespace Floci.Testcontainers.Aws.Tests;

public sealed class EmrContainersServiceTest : IAsyncLifetime
{
    private const string Role = "arn:aws:iam::000000000000:role/emr-job";

    // No EKS cluster of this name exists, so a job run fails the way AWS documents it.
    private const string EksCluster = "no-such-eks-cluster";

    private readonly FlociContainer _floci = new FlociBuilder(TestImages.Floci)
        .WithEmrContainers(new EmrContainersConfig())
        .Build();

    public Task InitializeAsync() => _floci.StartAsync();

    public Task DisposeAsync() => _floci.DisposeAsync().AsTask();

    private AmazonEMRContainersClient CreateClient()
    {
        return new AmazonEMRContainersClient(
            _floci.AccessKey,
            _floci.SecretKey,
            new AmazonEMRContainersConfig
            {
                ServiceURL = _floci.GetEndpoint(),
                AuthenticationRegion = _floci.Region,
                Timeout = TimeSpan.FromSeconds(30),
            });
    }

    private static async Task<List<VirtualCluster>> ListRunningVirtualClustersAsync(AmazonEMRContainersClient emrContainers)
    {
        var response = await emrContainers.ListVirtualClustersAsync(new ListVirtualClustersRequest
        {
            States = new List<string> { VirtualClusterState.RUNNING },
        });
        return response.VirtualClusters ?? new List<VirtualCluster>();
    }

    [Fact]
    public async Task VirtualClusterAndJobRunLifecycle()
    {
        using var emrContainers = CreateClient();

        var created = await emrContainers.CreateVirtualClusterAsync(new CreateVirtualClusterRequest
        {
            Name = "test-virtual-cluster-" + Guid.NewGuid().ToString("N"),
            ClientToken = Guid.NewGuid().ToString(),
            ContainerProvider = new ContainerProvider
            {
                Type = ContainerProviderType.EKS,
                Id = EksCluster,
                Info = new ContainerInfo { EksInfo = new EksInfo { Namespace = "spark" } },
            },
        });
        var virtualClusterId = created.Id;
        Assert.False(string.IsNullOrEmpty(virtualClusterId), "CreateVirtualCluster must return a non-empty id.");

        var deleted = false;
        try
        {
            var cluster = (await emrContainers.DescribeVirtualClusterAsync(new DescribeVirtualClusterRequest
            {
                Id = virtualClusterId,
            })).VirtualCluster;

            Assert.Equal(VirtualClusterState.RUNNING, cluster.State);
            Assert.Equal("spark", cluster.ContainerProvider.Info.EksInfo.Namespace);
            Assert.Contains(await ListRunningVirtualClustersAsync(emrContainers), c => c.Id == virtualClusterId);

            var runId = (await emrContainers.StartJobRunAsync(new StartJobRunRequest
            {
                VirtualClusterId = virtualClusterId,
                Name = "pi",
                ClientToken = Guid.NewGuid().ToString(),
                ExecutionRoleArn = Role,
                ReleaseLabel = "emr-7.5.0-latest",
                JobDriver = new JobDriver
                {
                    SparkSubmitJobDriver = new SparkSubmitJobDriver { EntryPoint = "s3://bucket/pi.py" },
                },
            })).Id;

            var run = (await emrContainers.DescribeJobRunAsync(new DescribeJobRunRequest
            {
                VirtualClusterId = virtualClusterId,
                Id = runId,
            })).JobRun;

            Assert.Equal(JobRunState.FAILED, run.State);
            Assert.Equal(FailureReason.CLUSTER_UNAVAILABLE, run.FailureReason);
            var runs = (await emrContainers.ListJobRunsAsync(new ListJobRunsRequest
            {
                VirtualClusterId = virtualClusterId,
            })).JobRuns ?? new List<JobRun>();
            Assert.Contains(runs, r => r.Id == runId);

            await emrContainers.DeleteVirtualClusterAsync(new DeleteVirtualClusterRequest { Id = virtualClusterId });
            deleted = true;

            Assert.DoesNotContain(await ListRunningVirtualClustersAsync(emrContainers), c => c.Id == virtualClusterId);
        }
        finally
        {
            if (!deleted)
            {
                try
                {
                    await emrContainers.DeleteVirtualClusterAsync(new DeleteVirtualClusterRequest { Id = virtualClusterId });
                }
                catch
                {
                    // Best-effort teardown — do not mask the primary assertion failure.
                }
            }
        }
    }
}
