# Port Chcker

Portable Windows utility for finding busy ports and freeing them by terminating the owning process.

## Features

- Lists busy TCP and UDP ports
- Shows the owning process name and PID
- Filters the current snapshot by port, protocol, PID, or process name
- Frees a selected port after confirmation by terminating the owning process
- Runs with Administrator privileges for reliable process termination

## Run

1. Publish the app:
   `dotnet publish src/PortChcker.App/PortChcker.App.csproj -c Release`
2. Run the generated executable from:
   `src/PortChcker.App/bin/Release/net10.0-windows/win-x64/publish/PortChcker.App.exe`
3. Accept the Administrator prompt.

## Notes

- `Refresh` rescans the machine for current busy ports.
- `Search` filters the current results without starting a new scan.
- `Free` kills the process that owns the selected port.
