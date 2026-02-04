# AH01 Simulator

## Objectives
- To simulate the role of **AH01 (client)** to connect to an ISP host via TCP/IP.
- To send the main protocol commands: `AH01.LINK.START`, `AH01.STITCH.START`, `AH01.STITCH.END`.
- To allow configuration of payload, local IP/Port (bind), and monitoring of TX/RX logs.

## Key Functions/Blocks
- `Simulator` (Main UI)
- `BuildSimulateCases()`: Creates a list of simulation commands for the combobox.
- `InitParamsGrid()`: Initializes the payload configuration table for `STITCH.START`.
- `ConnectUiAsync()` / `DisconnectUiAsync()`: Connects to/disconnects the host.
- `CheckClientEndpoint()`: Checks the local IP/Port (Auto/Manual).
- `UpdateUiConnected()` + `_blinkTimer`: updates the connection status.
- `AH01Client` (TCP client)
- `ConnectAsync()` / `DisconnectAsync()`: manages the connection lifecycle.
- `SendHeartbeatAsync()`: sends `AH01.LINK.START`.
- `SendStitchStartAsync()` / `SendStitchEndAsync()`: sends stitching commands.
- `SendLinkEndAsync()`: notifies the host when the client disconnects.
- `SetLocalEndpoint()`: binds the local IP/Port before connecting (manual).

## Operation Flowchart
```mermaid
flowchart TD
  A[Start AH01 Simulator]--> B[Select Auto/Manual IP/Port]
  B--> C["Check IP/Port (if needed)"]
  C--> D[Connect to Host]
  D--> E{Connection successful?}
  E-- No --> F[Show error / log]
  E-- Yes --> G[Select simulation command]
  G--> H[Send LINK.START / STITCH.START / STITCH.END]
  H--> I[Receive response from Host]
  I--> J{Disconnect?}
  J-- Yes --> K[Send LINK.END]
  K--> L[Disconnect]
  J-- No --> G
