namespace PortChcker.Core.Abstractions;

public interface ICommandRunner
{
    Task<string> RunNetstatAsync(CancellationToken cancellationToken);
}
