using System.Diagnostics;
using PortChcker.Core.Abstractions;

namespace PortChcker.App.Services;

public sealed class NetstatCommandRunner : ICommandRunner
{
    public async Task<string> RunNetstatAsync(CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "netstat",
            Arguments = "-aon",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Failed to start netstat.");
        var stdout = await process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderr = await process.StandardError.ReadToEndAsync(cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(stderr) ? "netstat failed." : stderr.Trim());
        }

        return stdout;
    }
}
