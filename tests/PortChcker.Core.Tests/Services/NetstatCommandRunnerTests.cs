using PortChcker.App.Services;

namespace PortChcker.Core.Tests.Services;

public class NetstatCommandRunnerTests
{
    [Fact]
    public async Task RunNetstatAsync_ReturnsStandardOutput()
    {
        var runner = new NetstatCommandRunner();

        var output = await runner.RunNetstatAsync(CancellationToken.None);

        Assert.Contains("Proto", output);
    }
}
