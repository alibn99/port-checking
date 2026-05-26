# Port Chcker Windows App Design

## Goal

Build a portable Windows desktop app that helps the user find busy local network ports, identify the owning process, search for a specific port like `3000`, and free that port by killing the owning process after confirmation.

## Product Scope

### In scope

- Windows-only desktop app
- Portable distribution as a single runnable `.exe`
- Launches with Administrator privileges
- Manual refresh of busy ports
- Search box that filters the current table
- Per-row `Free` action that kills the owning process
- Clear success and error feedback

### Out of scope

- Auto-refresh
- Bulk kill or "free all" actions
- Cross-platform support
- Background monitoring or tray behavior
- Advanced process management beyond freeing a port

## User Experience

The app is a single-window utility with a straightforward workflow:

1. The app opens and scans current busy ports.
2. The user can browse a table of results or search for a port, PID, or process name.
3. The user presses `Refresh` when they want a new snapshot.
4. The user presses `Free` on a row to release the port.
5. The app shows a confirmation dialog with the port, process name, and PID.
6. If confirmed, the app kills that process and refreshes the table.

## Main Window Layout

The window contains:

- App title and admin status indicator
- Search input at the top
- `Search` button that applies the current filter text to the current dataset
- `Refresh` button for rescanning the system
- Results table with the following columns:
  - `Port`
  - `Protocol`
  - `Process`
  - `PID`
  - `Action`
- One `Free` button per row
- Lightweight status text for result count and action feedback

Pressing `Search` or `Enter` filters the currently loaded rows in memory. Search does not trigger a new system scan.

## Technical Approach

### Stack

- `C#`
- `.NET 10`
- `WPF`

### Packaging

- Publish as a portable Windows executable
- Prefer self-contained single-file output for simple sharing
- Include an application manifest that requests `requireAdministrator`

## Architecture

Use a small MVVM-style structure so the UI stays simple while system operations remain testable.

### UI layer

- `MainWindow`
- `MainViewModel`

Responsibilities:

- Render current rows
- Track the search text
- Trigger refresh and free-port commands
- Show confirmation and result messages

### Service layer

- `PortScannerService`
- `ProcessInfoService`
- `PortReleaseService`

Responsibilities:

- Scan current busy ports from Windows
- Resolve process names from PIDs
- Kill the selected process safely

### Supporting models

- `PortEntry`
- Optional parser/result helpers for netstat parsing

## Data Model

`PortEntry` should contain:

- `Port` as integer
- `Protocol` as string (`TCP` or `UDP`)
- `ProcessId` as integer
- `ProcessName` as string
- `CanFree` as boolean

The UI can also maintain a filtered view of the full result set rather than mutating the raw source list.

## Port Discovery

The app uses `netstat -aon` to get active port bindings and owning PIDs.

### Scan flow

1. Start a process for `netstat -aon`
2. Capture stdout
3. Parse result lines into structured records
4. Extract protocol, local port, and PID
5. Resolve each PID to a process name
6. Build table rows for display

### Busy-port interpretation

The app treats a port as relevant when it appears in the local port column of `netstat` output. This supports the user's main scenario of finding what is occupying ports like `3000`.

When multiple rows reference the same port and PID pair, the app should collapse duplicates where reasonable so the table remains readable.

## Search Behavior

Search runs against the already-loaded dataset and should match:

- Exact or partial port text
- PID text
- Process name text

Expected examples:

- Searching `3000` shows the row for port `3000`
- Searching `node` shows rows owned by `node.exe`
- Searching `14428` shows rows with PID `14428`

## Free-Port Behavior

The `Free` button frees a port by killing the owning process.

### Action flow

1. User presses `Free`
2. App shows a confirmation dialog:
   - port
   - process name
   - PID
3. If the user confirms, call the release service
4. Release service locates the process by PID
5. Kill the process
6. Show success or failure feedback
7. Refresh the table

If the process has already exited by the time the action runs, the app treats it as effectively released and still refreshes the table.

## Error Handling

### Scan failures

- If `netstat` fails or returns unusable output, show a clear error message
- Keep the app responsive and avoid crashing the window

### Process lookup failures

- If a PID cannot be resolved to a running process, show a fallback name such as `Unknown` or `Exited`

### Kill failures

- If the process cannot be terminated, show the Windows error message when possible
- Leave the row visible until the next refresh confirms whether the port is still busy

### Safety

- No bulk kill action
- Confirmation required before killing
- Admin rights requested at launch instead of failing later during kill

## Testing Strategy

### Unit tests

- Parse representative `netstat` output into `PortEntry` records
- Verify search filtering by port, PID, and process name
- Verify behavior when process lookup returns missing or inaccessible processes

### Isolation seams

- Keep netstat execution behind an interface or small service boundary
- Keep process termination behind an interface or small service boundary

This allows parser and view-model behavior to be tested without killing real processes.

### Manual verification

On Windows:

1. Start a known local server on port `3000`
2. Launch the app as administrator
3. Confirm the table shows port `3000` and the owning process
4. Search for `3000`
5. Press `Free`
6. Confirm the dialog details are correct
7. Confirm the process exits and the port disappears after refresh

## Implementation Notes

- The initial version should prioritize correctness and clarity over UI complexity
- Keep the codebase small and focused on the single-job utility
- Prefer explicit service boundaries so adding export, sorting, or richer details later stays straightforward
