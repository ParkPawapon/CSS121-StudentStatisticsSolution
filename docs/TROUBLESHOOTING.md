# Troubleshooting

## Missing .NET Runtime
Error: "You must install or update .NET to run this application."
- Install the .NET 9 SDK/runtime from Microsoft.

## macOS Gatekeeper Blocks .command
- Right-click the .command file and choose "Open" the first time.

## GUI Does Not Launch
- Ensure `StudentStatisticsGui` builds with `dotnet build StudentStatisticsGui`.
- Verify that Avalonia packages restored successfully.

## Fonts or UI Look Incorrect
- This is a local UI issue; try cleaning and rebuilding the project:
  - `dotnet clean`
  - `dotnet build`
