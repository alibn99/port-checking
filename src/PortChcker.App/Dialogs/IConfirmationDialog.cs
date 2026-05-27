using PortChcker.Core.Models;

namespace PortChcker.App.Dialogs;

public interface IConfirmationDialog
{
    bool ConfirmKill(PortEntry entry);
}
