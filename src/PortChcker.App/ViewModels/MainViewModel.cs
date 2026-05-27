using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PortChcker.App.Dialogs;
using PortChcker.Core.Actions;
using PortChcker.Core.Filtering;
using PortChcker.Core.Models;
using PortChcker.Core.Scanning;

namespace PortChcker.App.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly IPortSnapshotService snapshotService;
    private readonly IPortReleaseService releaseService;
    private readonly IConfirmationDialog confirmationDialog;
    private readonly ObservableCollection<PortEntry> visibleEntries = new();
    private List<PortEntry> allEntries = new();
    private string searchText = string.Empty;
    private string statusMessage = "Ready.";

    public MainViewModel(
        IPortSnapshotService snapshotService,
        IPortReleaseService releaseService,
        IConfirmationDialog confirmationDialog)
    {
        this.snapshotService = snapshotService;
        this.releaseService = releaseService;
        this.confirmationDialog = confirmationDialog;
        VisibleEntries = new ReadOnlyObservableCollection<PortEntry>(visibleEntries);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ReadOnlyObservableCollection<PortEntry> VisibleEntries { get; }

    public string SearchText
    {
        get => searchText;
        set
        {
            if (searchText == value)
            {
                return;
            }

            searchText = value;
            OnPropertyChanged();
        }
    }

    public string StatusMessage
    {
        get => statusMessage;
        private set
        {
            if (statusMessage == value)
            {
                return;
            }

            statusMessage = value;
            OnPropertyChanged();
        }
    }

    public async Task RefreshAsync()
    {
        allEntries = (await snapshotService.GetBusyPortsAsync(CancellationToken.None)).ToList();
        ApplySearch();
        StatusMessage = $"Busy ports found: {VisibleEntries.Count}";
    }

    public void ApplySearch()
    {
        visibleEntries.Clear();

        foreach (var entry in PortEntryFilter.Apply(allEntries, SearchText))
        {
            visibleEntries.Add(entry);
        }

        OnPropertyChanged(nameof(VisibleEntries));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
