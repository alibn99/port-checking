using PortChcker.Core.Abstractions;
using PortChcker.Core.Scanning;

namespace PortChcker.Core.Tests.Scanning;

public class PortSnapshotServiceTests
{
    [Fact]
    public async Task GetBusyPortsAsync_UsesProcessNamesWhenAvailable()
    {
        var runner = new FakeCommandRunner("""
  Proto  Local Address          Foreign Address        State           PID
  TCP    0.0.0.0:3000           0.0.0.0:0              LISTENING       1234
""");
        var catalog = new FakeProcessCatalog(new Dictionary<int, string> { [1234] = "node.exe" });
        var service = new PortSnapshotService(runner, catalog);

        var results = await service.GetBusyPortsAsync(CancellationToken.None);

        var entry = Assert.Single(results);
        Assert.Equal("node.exe", entry.ProcessName);
    }

    [Fact]
    public async Task GetBusyPortsAsync_UsesExitedWhenProcessIsMissing()
    {
        var runner = new FakeCommandRunner("""
  Proto  Local Address          Foreign Address        State           PID
  TCP    0.0.0.0:3000           0.0.0.0:0              LISTENING       1234
""");
        var catalog = new FakeProcessCatalog(new Dictionary<int, string>());
        var service = new PortSnapshotService(runner, catalog);

        var results = await service.GetBusyPortsAsync(CancellationToken.None);

        Assert.Equal("Exited", Assert.Single(results).ProcessName);
    }

    private sealed class FakeCommandRunner(string output) : ICommandRunner
    {
        public Task<string> RunNetstatAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(output);
        }
    }

    private sealed class FakeProcessCatalog(Dictionary<int, string> processes) : IProcessCatalog
    {
        public string GetProcessName(int processId)
        {
            return processes.TryGetValue(processId, out var processName) ? processName : string.Empty;
        }
    }
}
