using PortChcker.Core.Models;

namespace PortChcker.Core.Actions;

public interface IPortReleaseService
{
    void FreePort(PortEntry entry);
}
