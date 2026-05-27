namespace PortChcker.Core.Models;

public sealed record PortEntry(int Port, string Protocol, int ProcessId, string ProcessName);
