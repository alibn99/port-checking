using PortChcker.Core.Models;

namespace PortChcker.Core.Filtering;

public static class PortEntryFilter
{
    public static IEnumerable<PortEntry> Apply(IEnumerable<PortEntry> entries, string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return entries;
        }

        var normalized = query.Trim();

        return entries.Where(entry =>
            entry.Port.ToString().Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
            entry.ProcessId.ToString().Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
            entry.ProcessName.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
            entry.Protocol.Contains(normalized, StringComparison.OrdinalIgnoreCase));
    }
}
