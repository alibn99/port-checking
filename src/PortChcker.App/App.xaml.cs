using System.Windows;
using PortChcker.App.Dialogs;
using PortChcker.App.Services;
using PortChcker.App.ViewModels;
using PortChcker.Core.Actions;
using PortChcker.Core.Scanning;

namespace PortChcker.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var commandRunner = new NetstatCommandRunner();
        var processCatalog = new WindowsProcessCatalog();
        var processTerminator = new WindowsProcessTerminator();
        var snapshotService = new PortSnapshotService(commandRunner, processCatalog);
        var releaseService = new PortReleaseService(processTerminator);
        var confirmationDialog = new ConfirmationDialog();
        var viewModel = new MainViewModel(snapshotService, releaseService, confirmationDialog);
        var window = new MainWindow(viewModel);

        MainWindow = window;
        window.Show();
    }
}
