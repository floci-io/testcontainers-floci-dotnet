using System;
using System.Collections.Generic;
using System.Linq;

namespace Floci.Testcontainers.Core;

/// <summary>Validates inclusive TCP port ranges before publishing configuration.</summary>
internal static class PortRange
{
    internal static int Maximum(int basePort, int count)
    {
        if (basePort < 1 || basePort > 65535) { throw new ArgumentOutOfRangeException(nameof(basePort), "The first port must be between 1 and 65535."); }
        if (count < 1 || count > 65536 - basePort) { throw new ArgumentOutOfRangeException(nameof(count), "The range must contain at least one port and end at or below 65535."); }
        return basePort + count - 1;
    }

    internal static IReadOnlyCollection<int> Ports(int basePort, int count)
    {
        _ = Maximum(basePort, count);
        return Enumerable.Range(basePort, count).ToArray();
    }
}
