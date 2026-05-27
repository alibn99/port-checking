using PortChcker.Core.Abstractions;
using PortChcker.Core.Models;
using PortChcker.Core.Parsing;

namespace PortChcker.Core.Scanning;

public sealed class PortSnapshotService(ICommandRunner commandRunner, IProcessCatalog processCatalog) : IPortSnapshotService
{
    public async Task<IReadOnlyList<PortEntry>> GetBusyPortsAsync(CancellationToken cancellationToken)
    {
        var output = await commandRunner.RunNetstatAsync(cancellationToken);
        var parsed = NetstatParser.Parse(output);

        return parsed
            .Select(entry =>
            {
                var processName = processCatalog.GetProcessName(entry.ProcessId);
                return entry with { ProcessName = string.IsNullOrWhiteSpace(processName) ? "Exited" : processName };
            })
            .ToArray();
    }
}
