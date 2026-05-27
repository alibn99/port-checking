using System.Text.RegularExpressions;
using PortChcker.Core.Models;

namespace PortChcker.Core.Parsing;

public static partial class NetstatParser
{
    [GeneratedRegex(@"\s+")]
    private static partial Regex Splitter();

    public static IReadOnlyList<PortEntry> Parse(string output)
    {
        var entries = new List<PortEntry>();

        foreach (var rawLine in output.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
        {
            var line = rawLine.Trim();
            if (!line.StartsWith("TCP", StringComparison.OrdinalIgnoreCase) &&
                !line.StartsWith("UDP", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var columns = Splitter().Split(line);
            if (columns.Length < 4)
            {
                continue;
            }

            var protocol = columns[0].ToUpperInvariant();
            var localAddress = columns[1];
            var pidColumn = protocol == "UDP" ? columns[3] : columns[^1];

            if (!TryParsePort(localAddress, out var port) || !int.TryParse(pidColumn, out var processId))
            {
                continue;
            }

            entries.Add(new PortEntry(port, protocol, processId, "Unknown"));
        }

        return entries
            .GroupBy(entry => new { entry.Port, entry.Protocol, entry.ProcessId })
            .Select(group => group.First())
            .OrderBy(entry => entry.Port)
            .ToArray();
    }

    private static bool TryParsePort(string localAddress, out int port)
    {
        port = 0;

        var separator = localAddress.LastIndexOf(':');
        if (separator < 0)
        {
            return false;
        }

        return int.TryParse(localAddress[(separator + 1)..], out port);
    }
}
