namespace PortChcker.Core.Abstractions;

public interface IProcessTerminator
{
    void KillProcess(int processId);
}
