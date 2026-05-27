using PortChcker.Core.Parsing;

namespace PortChcker.Core.Tests.Parsing;

public class NetstatParserTests
{
    [Fact]
    public void Parse_ReturnsListeningEntriesWithPortsAndPids()
    {
        var output = """
  Proto  Local Address          Foreign Address        State           PID
  TCP    0.0.0.0:3000           0.0.0.0:0              LISTENING       1234
  TCP    127.0.0.1:5173         0.0.0.0:0              LISTENING       4321
  UDP    0.0.0.0:5353           *:*                                    9999
""";

        var results = NetstatParser.Parse(output).ToArray();

        Assert.Collection(results,
            first =>
            {
                Assert.Equal(3000, first.Port);
                Assert.Equal("TCP", first.Protocol);
                Assert.Equal(1234, first.ProcessId);
            },
            second =>
            {
                Assert.Equal(5173, second.Port);
                Assert.Equal("TCP", second.Protocol);
                Assert.Equal(4321, second.ProcessId);
            },
            third =>
            {
                Assert.Equal(5353, third.Port);
                Assert.Equal("UDP", third.Protocol);
                Assert.Equal(9999, third.ProcessId);
            });
    }
}
