# Architecture

## Overview
The solution is organized into three projects with clear dependency boundaries.

## Projects and Responsibilities
- StudentStatisticsApp
  - Domain model (Student)
  - Statistical calculations (StudentStatistics)
  - Console entry point

- StudentStatisticsGui
  - Avalonia UI
  - ViewModel that prepares data for display
  - References StudentStatisticsApp for all calculations

- StudentStatistics.Tests
  - Unit tests for StudentStatistics logic
  - References StudentStatisticsApp

## Dependency Rules
- StudentStatisticsApp has no dependency on GUI or tests
- StudentStatisticsGui depends only on StudentStatisticsApp
- StudentStatistics.Tests depends only on StudentStatisticsApp

## Data Flow (GUI)
1. Sample student data is created in MainWindowViewModel.
2. StudentStatistics.Summarize computes all statistics.
3. ViewModel formats text and exposes rows for the DataGrid.
4. UI binds to the ViewModel and renders the table + summary.

## Data Flow (Console)
1. Sample student data is created in Program.Main.
2. StudentStatistics methods compute statistics and grades.
3. Output is written to the console.
