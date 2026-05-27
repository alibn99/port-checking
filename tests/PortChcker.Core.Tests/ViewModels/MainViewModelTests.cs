using PortChcker.App.Dialogs;
using PortChcker.App.ViewModels;
using PortChcker.Core.Actions;
using PortChcker.Core.Models;
using PortChcker.Core.Scanning;

namespace PortChcker.Core.Tests.ViewModels;

public class MainViewModelTests
{
    [Fact]
    public async Task RefreshAsync_LoadsEntriesIntoVisibleCollection()
    {
        var snapshotService = new StubPortSnapshotService(new[]
        {
            new PortEntry(3000, "TCP", 1234, "node.exe"),
        });
        var dialog = new StubConfirmationDialog(true);
        var releaseService = new StubPortReleaseService();
        var viewModel = new MainViewModel(snapshotService, releaseService, dialog);

        await viewModel.RefreshAsync();

        var entry = Assert.Single(viewModel.VisibleEntries);
        Assert.Equal(3000, entry.Port);
    }

    private sealed class StubPortSnapshotService(IReadOnlyList<PortEntry> entries) : IPortSnapshotService
    {
        public Task<IReadOnlyList<PortEntry>> GetBusyPortsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(entries);
        }
    }

    private sealed class StubPortReleaseService : IPortReleaseService
    {
        public void FreePort(PortEntry entry)
        {
        }
    }

    private sealed class StubConfirmationDialog(bool result) : IConfirmationDialog
    {
        public bool ConfirmKill(PortEntry entry)
        {
            return result;
        }
    }
}
