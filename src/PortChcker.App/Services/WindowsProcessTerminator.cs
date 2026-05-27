using System.Diagnostics;
using PortChcker.Core.Abstractions;

namespace PortChcker.App.Services;

public sealed class WindowsProcessTerminator : IProcessTerminator
{
    public void KillProcess(int processId)
    {
        try
        {
            using var process = Process.GetProcessById(processId);
            if (process.HasExited)
            {
                return;
            }

            process.Kill();
            process.WaitForExit(5000);
        }
        catch (ArgumentException)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }
}
