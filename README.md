# Student Statistics Solution

Status: Active (educational/reference)

## Overview
This solution calculates basic statistics for a fixed set of students and presents results in two ways:
- Console app output
- Cross-platform GUI using Avalonia

All data is in-memory. No database, no files, no external services.

## Projects
- StudentStatisticsApp: core domain logic + console runner
- StudentStatisticsGui: Avalonia desktop GUI (Windows/macOS/Linux)
- StudentStatistics.Tests: unit tests for core logic

## Key Features
- Max/Min student by score (tie-break by Id)
- Average, Median, Mode, Standard Deviation
- Grade assignment using average and standard deviation
- GUI table + summary output

## Tech Stack
- .NET 9 (C#)
- Avalonia UI 11.x
- xUnit + Microsoft.NET.Test.Sdk

## Requirements
- .NET 9 SDK installed

## Quick Start
Console:
- macOS/Linux: `dotnet run --project StudentStatisticsApp`
- Windows: `dotnet run --project StudentStatisticsApp`

GUI:
- macOS/Linux: `dotnet run --project StudentStatisticsGui`
- Windows: `dotnet run --project StudentStatisticsGui`

Double-click helper scripts:
- Console: `RunStudentStatistics.command`, `RunStudentStatistics.bat`
- GUI: `RunStudentStatisticsGui.command`, `RunStudentStatisticsGui.bat`

## Build & Test
- Build: `dotnet build`
- Test: `dotnet test`

## Publish (self-contained)
See `docs/PUBLISHING.md`.

## Documentation Index
- `docs/ARCHITECTURE.md`
- `docs/BUILD_AND_RUN.md`
- `docs/CONFIGURATION.md`
- `docs/CONTRIBUTING.md`
- `docs/OPERATIONS.md`
- `docs/PUBLISHING.md`
- `docs/SECURITY.md`
- `docs/TESTING.md`
- `docs/TROUBLESHOOTING.md`
- `docs/CHANGELOG.md`

## Project Structure
- `StudentStatisticsApp/`
- `StudentStatisticsGui/`
- `StudentStatistics.Tests/`
- `docs/`

## Configuration
No external configuration. Sample data lives in:
- Console: `StudentStatisticsApp/Program.cs`
- GUI: `StudentStatisticsGui/ViewModels/MainWindowViewModel.cs`

## License
Copyright (c) 2026 ParkPawapon. All rights reserved.
See `LICENSE` for full terms.

## Support
Contact the project owner/maintainer for questions or changes.
