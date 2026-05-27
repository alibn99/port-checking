using PortChcker.Core.Actions;
using PortChcker.Core.Abstractions;
using PortChcker.Core.Models;

namespace PortChcker.Core.Tests.Actions;

public class PortReleaseServiceTests
{
    [Fact]
    public void FreePort_KillsOwningProcess()
    {
        var terminator = new RecordingProcessTerminator();
        var service = new PortReleaseService(terminator);

        service.FreePort(new PortEntry(3000, "TCP", 1234, "node.exe"));

        Assert.Equal(1234, terminator.LastKilledProcessId);
    }

    private sealed class RecordingProcessTerminator : IProcessTerminator
    {
        public int LastKilledProcessId { get; private set; }

        public void KillProcess(int processId)
        {
            LastKilledProcessId = processId;
        }
    }
}
