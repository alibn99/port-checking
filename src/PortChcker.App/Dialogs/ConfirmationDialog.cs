using System.Windows;
using PortChcker.Core.Models;

namespace PortChcker.App.Dialogs;

public sealed class ConfirmationDialog : IConfirmationDialog
{
    public bool ConfirmKill(PortEntry entry)
    {
        var result = MessageBox.Show(
            $"Free port {entry.Port} by terminating {entry.ProcessName} (PID {entry.ProcessId})?",
            "Confirm Free Port",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        return result == MessageBoxResult.Yes;
    }
}
