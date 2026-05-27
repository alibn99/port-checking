using PortChcker.Core.Filtering;
using PortChcker.Core.Models;

namespace PortChcker.Core.Tests.Filtering;

public class PortEntryFilterTests
{
    [Fact]
    public void Apply_WhenQueryIsEmpty_ReturnsAllEntries()
    {
        var entries = new[]
        {
            new PortEntry(3000, "TCP", 1234, "node.exe"),
            new PortEntry(5173, "TCP", 4321, "vite.exe"),
        };

        var results = PortEntryFilter.Apply(entries, string.Empty).ToArray();

        Assert.Equal(2, results.Length);
    }
}
