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

    [Fact]
    public async Task ApplySearch_FiltersVisibleEntries()
    {
        var snapshotService = new StubPortSnapshotService(new[]
        {
            new PortEntry(3000, "TCP", 1234, "node.exe"),
            new PortEntry(5173, "TCP", 9999, "vite.exe"),
        });
        var dialog = new StubConfirmationDialog(true);
        var releaseService = new StubPortReleaseService();
        var viewModel = new MainViewModel(snapshotService, releaseService, dialog)
        {
            SearchText = "3000",
        };

        await viewModel.RefreshAsync();
        viewModel.ApplySearch();

        var entry = Assert.Single(viewModel.VisibleEntries);
        Assert.Equal(3000, entry.Port);
    }

    [Fact]
    public async Task FreePortAsync_ConfirmsKillsAndRefreshes()
    {
        var snapshotService = new SequencedPortSnapshotService(
            new[] { new PortEntry(3000, "TCP", 1234, "node.exe") },
            Array.Empty<PortEntry>());
        var dialog = new StubConfirmationDialog(true);
        var releaseService = new StubPortReleaseService();
        var viewModel = new MainViewModel(snapshotService, releaseService, dialog);

        await viewModel.RefreshAsync();
        await viewModel.FreePortAsync(viewModel.VisibleEntries.Single());

        Assert.Equal(1234, releaseService.LastFreedProcessId);
        Assert.Empty(viewModel.VisibleEntries);
    }

    private sealed class StubPortSnapshotService(IReadOnlyList<PortEntry> entries) : IPortSnapshotService
    {
        public Task<IReadOnlyList<PortEntry>> GetBusyPortsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(entries);
        }
    }

    private sealed class SequencedPortSnapshotService(params IReadOnlyList<PortEntry>[] snapshots) : IPortSnapshotService
    {
        private readonly Queue<IReadOnlyList<PortEntry>> remainingSnapshots = new(snapshots);

        public Task<IReadOnlyList<PortEntry>> GetBusyPortsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(remainingSnapshots.Count > 0 ? remainingSnapshots.Dequeue() : Array.Empty<PortEntry>());
        }
    }

    private sealed class StubPortReleaseService : IPortReleaseService
    {
        public int LastFreedProcessId { get; private set; }

        public void FreePort(PortEntry entry)
        {
            LastFreedProcessId = entry.ProcessId;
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
