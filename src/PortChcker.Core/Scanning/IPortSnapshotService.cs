using PortChcker.Core.Models;

namespace PortChcker.Core.Scanning;

public interface IPortSnapshotService
{
    Task<IReadOnlyList<PortEntry>> GetBusyPortsAsync(CancellationToken cancellationToken);
}
