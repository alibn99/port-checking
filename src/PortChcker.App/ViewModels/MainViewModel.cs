using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PortChcker.App.Commands;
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
        SearchCommand = new RelayCommand(ApplySearch);
        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
        FreePortCommand = new AsyncRelayCommand<PortEntry>(FreePortAsync, entry => entry is not null);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ReadOnlyObservableCollection<PortEntry> VisibleEntries { get; }

    public ICommand SearchCommand { get; }

    public ICommand RefreshCommand { get; }

    public ICommand FreePortCommand { get; }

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
        try
        {
            allEntries = (await snapshotService.GetBusyPortsAsync(CancellationToken.None)).ToList();
            ApplySearch();
        }
        catch (Exception ex)
        {
            allEntries = new List<PortEntry>();
            visibleEntries.Clear();
            StatusMessage = ex.Message;
            OnPropertyChanged(nameof(VisibleEntries));
        }
    }

    public void ApplySearch()
    {
        visibleEntries.Clear();

        foreach (var entry in PortEntryFilter.Apply(allEntries, SearchText))
        {
            visibleEntries.Add(entry);
        }

        StatusMessage = $"Busy ports found: {VisibleEntries.Count}";
        OnPropertyChanged(nameof(VisibleEntries));
    }

    public async Task FreePortAsync(PortEntry entry)
    {
        if (!confirmationDialog.ConfirmKill(entry))
        {
            StatusMessage = "Free port canceled.";
            return;
        }

        try
        {
            releaseService.FreePort(entry);
            await RefreshAsync();
            StatusMessage = $"Freed port {entry.Port}.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
