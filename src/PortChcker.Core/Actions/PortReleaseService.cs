using PortChcker.Core.Abstractions;
using PortChcker.Core.Models;

namespace PortChcker.Core.Actions;

public sealed class PortReleaseService(IProcessTerminator processTerminator) : IPortReleaseService
{
    public void FreePort(PortEntry entry)
    {
        processTerminator.KillProcess(entry.ProcessId);
    }
}
