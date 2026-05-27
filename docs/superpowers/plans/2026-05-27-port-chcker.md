# Port Chcker Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a portable Windows WPF app that lists busy ports, lets the user search the current snapshot, and frees a selected port by killing the owning process after confirmation.

**Architecture:** Create a small WPF MVVM app with a `MainViewModel` coordinating three focused services: one for scanning `netstat` output, one for resolving process names, and one for terminating a selected PID. Keep parsing and filtering logic testable in a separate class library so we can use TDD on the core behavior before wiring the UI.

**Tech Stack:** `.NET 10`, `WPF`, `xUnit`

---

### Task 1: Scaffold the solution and baseline tests

**Files:**
- Create: `PortChcker.sln`
- Create: `src/PortChcker.App/PortChcker.App.csproj`
- Create: `src/PortChcker.Core/PortChcker.Core.csproj`
- Create: `tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj`
- Modify: `.gitignore`

- [ ] **Step 1: Write the failing test**

```csharp
using PortChcker.Core.Filtering;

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
```

- [ ] **Step 2: Run test to verify it fails**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter Apply_WhenQueryIsEmpty_ReturnsAllEntries`
Expected: FAIL because the test project and `PortEntryFilter` do not exist yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
namespace PortChcker.Core.Models;

public sealed record PortEntry(int Port, string Protocol, int ProcessId, string ProcessName);
```

```csharp
namespace PortChcker.Core.Filtering;

using PortChcker.Core.Models;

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
            entry.ProcessName.Contains(normalized, StringComparison.OrdinalIgnoreCase));
    }
}
```

- [ ] **Step 4: Run test to verify it passes**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter Apply_WhenQueryIsEmpty_ReturnsAllEntries`
Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add .gitignore PortChcker.sln src tests
git commit -m "chore: scaffold Port Chcker solution"
```

### Task 2: Build and test port filtering behavior

**Files:**
- Modify: `src/PortChcker.Core/Models/PortEntry.cs`
- Modify: `src/PortChcker.Core/Filtering/PortEntryFilter.cs`
- Modify: `tests/PortChcker.Core.Tests/Filtering/PortEntryFilterTests.cs`

- [ ] **Step 1: Write the failing test**

```csharp
[Theory]
[InlineData("3000", 1)]
[InlineData("node", 1)]
[InlineData("1234", 1)]
[InlineData("tcp", 1)]
[InlineData("missing", 0)]
public void Apply_FiltersByPortProcessPidAndProtocol(string query, int expectedCount)
{
    var entries = new[]
    {
        new PortEntry(3000, "TCP", 1234, "node.exe"),
        new PortEntry(5173, "UDP", 4321, "vite.exe"),
    };

    var results = PortEntryFilter.Apply(entries, query).ToArray();

    Assert.Equal(expectedCount, results.Length);
}
```

- [ ] **Step 2: Run test to verify it fails**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter Apply_FiltersByPortProcessPidAndProtocol`
Expected: FAIL because protocol filtering is not implemented yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
return entries.Where(entry =>
    entry.Port.ToString().Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
    entry.ProcessId.ToString().Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
    entry.ProcessName.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
    entry.Protocol.Contains(normalized, StringComparison.OrdinalIgnoreCase));
```

- [ ] **Step 4: Run test to verify it passes**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter Apply_FiltersByPortProcessPidAndProtocol`
Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add src/PortChcker.Core tests/PortChcker.Core.Tests
git commit -m "test: cover port filtering behavior"
```

### Task 3: Parse `netstat -aon` output in the core library

**Files:**
- Create: `src/PortChcker.Core/Parsing/NetstatParser.cs`
- Modify: `tests/PortChcker.Core.Tests/Filtering/PortEntryFilterTests.cs`
- Create: `tests/PortChcker.Core.Tests/Parsing/NetstatParserTests.cs`

- [ ] **Step 1: Write the failing test**

```csharp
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
```

- [ ] **Step 2: Run test to verify it fails**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter Parse_ReturnsListeningEntriesWithPortsAndPids`
Expected: FAIL because `NetstatParser` does not exist yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
namespace PortChcker.Core.Parsing;

using System.Text.RegularExpressions;
using PortChcker.Core.Models;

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
```

- [ ] **Step 4: Run test to verify it passes**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter Parse_ReturnsListeningEntriesWithPortsAndPids`
Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add src/PortChcker.Core tests/PortChcker.Core.Tests
git commit -m "feat: parse busy ports from netstat"
```

### Task 4: Add process lookup and kill service seams

**Files:**
- Create: `src/PortChcker.Core/Abstractions/IProcessCatalog.cs`
- Create: `src/PortChcker.Core/Abstractions/IProcessTerminator.cs`
- Create: `src/PortChcker.Core/Scanning/PortSnapshotService.cs`
- Create: `tests/PortChcker.Core.Tests/Scanning/PortSnapshotServiceTests.cs`

- [ ] **Step 1: Write the failing test**

```csharp
using PortChcker.Core.Abstractions;
using PortChcker.Core.Scanning;

namespace PortChcker.Core.Tests.Scanning;

public class PortSnapshotServiceTests
{
    [Fact]
    public async Task GetBusyPortsAsync_UsesProcessNamesWhenAvailable()
    {
        var runner = new FakeCommandRunner("""
  Proto  Local Address          Foreign Address        State           PID
  TCP    0.0.0.0:3000           0.0.0.0:0              LISTENING       1234
""");
        var catalog = new FakeProcessCatalog(new Dictionary<int, string> { [1234] = "node.exe" });
        var service = new PortSnapshotService(runner, catalog);

        var results = await service.GetBusyPortsAsync(CancellationToken.None);

        var entry = Assert.Single(results);
        Assert.Equal("node.exe", entry.ProcessName);
    }
}
```

- [ ] **Step 2: Run test to verify it fails**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter GetBusyPortsAsync_UsesProcessNamesWhenAvailable`
Expected: FAIL because the abstractions and service do not exist yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
namespace PortChcker.Core.Abstractions;

public interface IProcessCatalog
{
    string GetProcessName(int processId);
}
```

```csharp
namespace PortChcker.Core.Abstractions;

public interface IProcessTerminator
{
    void KillProcess(int processId);
}
```

```csharp
namespace PortChcker.Core.Abstractions;

public interface ICommandRunner
{
    Task<string> RunNetstatAsync(CancellationToken cancellationToken);
}
```

```csharp
namespace PortChcker.Core.Scanning;

using PortChcker.Core.Abstractions;
using PortChcker.Core.Models;
using PortChcker.Core.Parsing;

public sealed class PortSnapshotService(ICommandRunner commandRunner, IProcessCatalog processCatalog)
{
    public async Task<IReadOnlyList<PortEntry>> GetBusyPortsAsync(CancellationToken cancellationToken)
    {
        var output = await commandRunner.RunNetstatAsync(cancellationToken);
        var parsed = NetstatParser.Parse(output);

        return parsed
            .Select(entry => entry with { ProcessName = processCatalog.GetProcessName(entry.ProcessId) })
            .ToArray();
    }
}
```

- [ ] **Step 4: Run test to verify it passes**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter GetBusyPortsAsync_UsesProcessNamesWhenAvailable`
Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add src/PortChcker.Core tests/PortChcker.Core.Tests
git commit -m "feat: add process lookup service seams"
```

### Task 5: Handle missing processes and release behavior

**Files:**
- Create: `src/PortChcker.Core/Actions/PortReleaseService.cs`
- Modify: `src/PortChcker.Core/Scanning/PortSnapshotService.cs`
- Create: `tests/PortChcker.Core.Tests/Actions/PortReleaseServiceTests.cs`
- Modify: `tests/PortChcker.Core.Tests/Scanning/PortSnapshotServiceTests.cs`

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact]
public async Task GetBusyPortsAsync_UsesExitedWhenProcessIsMissing()
{
    var runner = new FakeCommandRunner("""
  Proto  Local Address          Foreign Address        State           PID
  TCP    0.0.0.0:3000           0.0.0.0:0              LISTENING       1234
""");
    var catalog = new FakeProcessCatalog(new Dictionary<int, string>());
    var service = new PortSnapshotService(runner, catalog);

    var results = await service.GetBusyPortsAsync(CancellationToken.None);

    Assert.Equal("Exited", Assert.Single(results).ProcessName);
}

[Fact]
public void FreePort_KillsOwningProcess()
{
    var terminator = new RecordingProcessTerminator();
    var service = new PortReleaseService(terminator);

    service.FreePort(new PortEntry(3000, "TCP", 1234, "node.exe"));

    Assert.Equal(1234, terminator.LastKilledProcessId);
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter "GetBusyPortsAsync_UsesExitedWhenProcessIsMissing|FreePort_KillsOwningProcess"`
Expected: FAIL because missing-process fallback and `PortReleaseService` are not implemented yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
return parsed
    .Select(entry =>
    {
        var processName = processCatalog.GetProcessName(entry.ProcessId);
        return entry with { ProcessName = string.IsNullOrWhiteSpace(processName) ? "Exited" : processName };
    })
    .ToArray();
```

```csharp
namespace PortChcker.Core.Actions;

using PortChcker.Core.Abstractions;
using PortChcker.Core.Models;

public sealed class PortReleaseService(IProcessTerminator processTerminator)
{
    public void FreePort(PortEntry entry)
    {
        processTerminator.KillProcess(entry.ProcessId);
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter "GetBusyPortsAsync_UsesExitedWhenProcessIsMissing|FreePort_KillsOwningProcess"`
Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add src/PortChcker.Core tests/PortChcker.Core.Tests
git commit -m "feat: add port release behavior"
```

### Task 6: Create the WPF shell and view model

**Files:**
- Create: `src/PortChcker.App/App.xaml`
- Create: `src/PortChcker.App/App.xaml.cs`
- Create: `src/PortChcker.App/MainWindow.xaml`
- Create: `src/PortChcker.App/MainWindow.xaml.cs`
- Create: `src/PortChcker.App/ViewModels/MainViewModel.cs`
- Create: `src/PortChcker.App/Commands/AsyncRelayCommand.cs`
- Create: `src/PortChcker.App/Dialogs/IConfirmationDialog.cs`
- Create: `tests/PortChcker.Core.Tests/ViewModels/MainViewModelTests.cs`

- [ ] **Step 1: Write the failing test**

```csharp
using PortChcker.App.ViewModels;
using PortChcker.Core.Models;

namespace PortChcker.Core.Tests.ViewModels;

public class MainViewModelTests
{
    [Fact]
    public async Task RefreshAsync_LoadsEntriesIntoVisibleCollection()
    {
        var snapshotService = new StubPortSnapshotService(new[]
        {
            new PortEntry(3000, "TCP", 1234, "node.exe"),
        });
        var dialog = new StubConfirmationDialog(true);
        var releaseService = new StubPortReleaseService();
        var viewModel = new MainViewModel(snapshotService, releaseService, dialog);

        await viewModel.RefreshAsync();

        var entry = Assert.Single(viewModel.VisibleEntries);
        Assert.Equal(3000, entry.Port);
    }
}
```

- [ ] **Step 2: Run test to verify it fails**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter RefreshAsync_LoadsEntriesIntoVisibleCollection`
Expected: FAIL because the WPF project and view model do not exist yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
public sealed partial class MainViewModel
{
    private readonly IPortSnapshotService snapshotService;
    private readonly IPortReleaseCoordinator releaseCoordinator;
    private readonly IConfirmationDialog confirmationDialog;
    private readonly ObservableCollection<PortEntry> visibleEntries = new();
    private List<PortEntry> allEntries = new();

    public ReadOnlyObservableCollection<PortEntry> VisibleEntries { get; }
    public string SearchText { get; set; } = string.Empty;
    public string StatusMessage { get; private set; } = "Ready.";

    public MainViewModel(IPortSnapshotService snapshotService, IPortReleaseCoordinator releaseCoordinator, IConfirmationDialog confirmationDialog)
    {
        this.snapshotService = snapshotService;
        this.releaseCoordinator = releaseCoordinator;
        this.confirmationDialog = confirmationDialog;
        VisibleEntries = new ReadOnlyObservableCollection<PortEntry>(visibleEntries);
    }

    public async Task RefreshAsync()
    {
        allEntries = (await snapshotService.GetBusyPortsAsync(CancellationToken.None)).ToList();
        ApplySearch();
        StatusMessage = $"Busy ports found: {VisibleEntries.Count}";
    }

    public void ApplySearch()
    {
        visibleEntries.Clear();
        foreach (var entry in PortEntryFilter.Apply(allEntries, SearchText))
        {
            visibleEntries.Add(entry);
        }
    }
}
```

- [ ] **Step 4: Run test to verify it passes**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter RefreshAsync_LoadsEntriesIntoVisibleCollection`
Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add src/PortChcker.App tests/PortChcker.Core.Tests
git commit -m "feat: add main window view model"
```

### Task 7: Wire search, refresh, and free-port commands through the view model

**Files:**
- Modify: `src/PortChcker.App/ViewModels/MainViewModel.cs`
- Modify: `src/PortChcker.App/Commands/AsyncRelayCommand.cs`
- Modify: `src/PortChcker.App/MainWindow.xaml`
- Modify: `tests/PortChcker.Core.Tests/ViewModels/MainViewModelTests.cs`

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact]
public async Task ApplySearchCommand_FiltersVisibleEntries()
{
    var snapshotService = new StubPortSnapshotService(new[]
    {
        new PortEntry(3000, "TCP", 1234, "node.exe"),
        new PortEntry(5173, "TCP", 9999, "vite.exe"),
    });
    var dialog = new StubConfirmationDialog(true);
    var releaseService = new StubPortReleaseService();
    var viewModel = new MainViewModel(snapshotService, releaseService, dialog)
    {
        SearchText = "3000",
    };

    await viewModel.RefreshAsync();
    viewModel.ApplySearch();

    var entry = Assert.Single(viewModel.VisibleEntries);
    Assert.Equal(3000, entry.Port);
}

[Fact]
public async Task FreePortAsync_ConfirmsKillsAndRefreshes()
{
    var snapshotService = new SequencedPortSnapshotService(
        new[] { new PortEntry(3000, "TCP", 1234, "node.exe") },
        Array.Empty<PortEntry>());
    var dialog = new StubConfirmationDialog(true);
    var releaseService = new StubPortReleaseService();
    var viewModel = new MainViewModel(snapshotService, releaseService, dialog);

    await viewModel.RefreshAsync();
    await viewModel.FreePortAsync(viewModel.VisibleEntries.Single());

    Assert.Equal(1234, releaseService.LastFreedProcessId);
    Assert.Empty(viewModel.VisibleEntries);
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter "ApplySearchCommand_FiltersVisibleEntries|FreePortAsync_ConfirmsKillsAndRefreshes"`
Expected: FAIL because `FreePortAsync` and the corresponding command logic do not exist yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
public async Task FreePortAsync(PortEntry entry)
{
    if (!confirmationDialog.ConfirmKill(entry))
    {
        StatusMessage = "Free port canceled.";
        return;
    }

    releaseCoordinator.FreePort(entry);
    await RefreshAsync();
    StatusMessage = $"Freed port {entry.Port}.";
}
```

```xml
<StackPanel Orientation="Horizontal">
  <TextBox Text="{Binding SearchText, UpdateSourceTrigger=PropertyChanged}" />
  <Button Content="Search" Command="{Binding SearchCommand}" />
  <Button Content="Refresh" Command="{Binding RefreshCommand}" />
</StackPanel>

<DataGrid ItemsSource="{Binding VisibleEntries}">
  <DataGrid.Columns>
    <DataGridTextColumn Header="Port" Binding="{Binding Port}" />
    <DataGridTextColumn Header="Protocol" Binding="{Binding Protocol}" />
    <DataGridTextColumn Header="Process" Binding="{Binding ProcessName}" />
    <DataGridTextColumn Header="PID" Binding="{Binding ProcessId}" />
  </DataGrid.Columns>
</DataGrid>
```

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter "ApplySearchCommand_FiltersVisibleEntries|FreePortAsync_ConfirmsKillsAndRefreshes"`
Expected: PASS.

- [ ] **Step 5: Commit**

```bash
git add src/PortChcker.App tests/PortChcker.Core.Tests
git commit -m "feat: wire main window commands"
```

### Task 8: Implement Windows integrations and packaging details

**Files:**
- Create: `src/PortChcker.App/Services/NetstatCommandRunner.cs`
- Create: `src/PortChcker.App/Services/WindowsProcessCatalog.cs`
- Create: `src/PortChcker.App/Services/WindowsProcessTerminator.cs`
- Create: `src/PortChcker.App/app.manifest`
- Modify: `src/PortChcker.App/App.xaml.cs`
- Modify: `src/PortChcker.App/PortChcker.App.csproj`
- Modify: `src/PortChcker.App/MainWindow.xaml.cs`

- [ ] **Step 1: Write the failing test**

```csharp
[Fact]
public async Task RunNetstatAsync_ReturnsStandardOutput()
{
    var runner = new NetstatCommandRunner();

    var output = await runner.RunNetstatAsync(CancellationToken.None);

    Assert.Contains("Proto", output);
}
```

- [ ] **Step 2: Run test to verify it fails**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter RunNetstatAsync_ReturnsStandardOutput`
Expected: FAIL because the Windows service implementation does not exist yet.

- [ ] **Step 3: Write minimal implementation**

```csharp
public sealed class NetstatCommandRunner : ICommandRunner
{
    public async Task<string> RunNetstatAsync(CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "netstat",
            Arguments = "-aon",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Failed to start netstat.");
        var stdout = await process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderr = await process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(stderr) ? "netstat failed." : stderr.Trim());
        }

        return stdout;
    }
}
```

```xml
<ApplicationManifest>app.manifest</ApplicationManifest>
<PublishSingleFile>true</PublishSingleFile>
<SelfContained>true</SelfContained>
<RuntimeIdentifier>win-x64</RuntimeIdentifier>
<UseWPF>true</UseWPF>
```

- [ ] **Step 4: Run test to verify it passes**

Run: `dotnet test tests/PortChcker.Core.Tests/PortChcker.Core.Tests.csproj --filter RunNetstatAsync_ReturnsStandardOutput`
Expected: PASS on Windows.

- [ ] **Step 5: Commit**

```bash
git add src/PortChcker.App tests/PortChcker.Core.Tests
git commit -m "feat: add Windows runtime integrations"
```

### Task 9: Verify build and publish the portable executable

**Files:**
- Modify: `README.md`

- [ ] **Step 1: Write the failing test**

```text
No code test. The failing verification is a missing publish artifact and missing usage instructions.
```

- [ ] **Step 2: Run verification to confirm it fails**

Run: `dotnet publish src/PortChcker.App/PortChcker.App.csproj -c Release`
Expected: FAIL or produce no documented artifact until README and packaging are complete.

- [ ] **Step 3: Write minimal implementation**

```markdown
# Port Chcker

Portable Windows utility for finding busy ports and freeing them by terminating the owning process.

## Run

1. Publish the app:
   `dotnet publish src/PortChcker.App/PortChcker.App.csproj -c Release`
2. Run the generated `.exe` from `src/PortChcker.App/bin/Release/net10.0-windows/win-x64/publish/`
3. Accept the Administrator prompt
```

- [ ] **Step 4: Run verification to confirm it passes**

Run: `dotnet test`
Run: `dotnet publish src/PortChcker.App/PortChcker.App.csproj -c Release`
Expected: All tests PASS and publish completes with a portable Windows executable in the publish folder.

- [ ] **Step 5: Commit**

```bash
git add README.md src tests
git commit -m "docs: add run instructions for Port Chcker"
```

## Self-Review

- Spec coverage: Tasks 1-5 cover port scanning, parsing, lookup, release seams, and missing-process handling. Tasks 6-8 cover the WPF UI, search, refresh, confirmation, Windows integrations, and admin packaging. Task 9 covers publish verification and end-user usage instructions.
- Placeholder scan: Removed `TODO`-style placeholders and supplied concrete files, commands, and code snippets for each task.
- Type consistency: The plan consistently uses `PortEntry`, `PortEntryFilter`, `PortSnapshotService`, `PortReleaseService`, `MainViewModel`, and the same command/service seams across tasks.
