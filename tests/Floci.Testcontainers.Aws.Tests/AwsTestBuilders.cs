using System;
using System.Linq;
using Floci.Testcontainers.Aws;

namespace Floci.Testcontainers.Aws.Tests;

internal static class AwsTestBuilders
{
    internal static FlociBuilder DisableAll(FlociBuilder builder)
    {
        foreach (var method in typeof(FlociBuilder).GetMethods().Where(method => method.Name.StartsWith("With", StringComparison.Ordinal)))
        {
            var parameters = method.GetParameters();
            if (parameters.Length != 1 || !typeof(FlociServiceConfig).IsAssignableFrom(parameters[0].ParameterType)) { continue; }
            var config = (FlociServiceConfig)Activator.CreateInstance(parameters[0].ParameterType)!;
            builder = (FlociBuilder)method.Invoke(builder, new object[] { config with { Enabled = false } })!;
        }
        return builder;
    }
}
