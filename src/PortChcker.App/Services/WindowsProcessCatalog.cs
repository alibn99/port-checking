using System.Diagnostics;
using System.IO;
using PortChcker.Core.Abstractions;

namespace PortChcker.App.Services;

public sealed class WindowsProcessCatalog : IProcessCatalog
{
    public string GetProcessName(int processId)
    {
        try
        {
            using var process = Process.GetProcessById(processId);
            var mainModulePath = process.MainModule?.FileName;
            if (!string.IsNullOrWhiteSpace(mainModulePath))
            {
                return Path.GetFileName(mainModulePath);
            }

            return string.IsNullOrWhiteSpace(process.ProcessName)
                ? string.Empty
                : $"{process.ProcessName}.exe";
        }
        catch
        {
            return string.Empty;
        }
    }
}
