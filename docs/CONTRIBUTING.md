# Contributing

## Workflow
1. Create a branch
2. Make changes
3. Run tests (`dotnet test`)
4. Open a pull request or share the patch

## Coding Standards
- Keep domain logic in StudentStatisticsApp
- Keep UI logic in StudentStatisticsGui
- Avoid duplicating calculations in the UI
- Prefer small, focused methods

## Commit Messages
Use clear, action-oriented messages, for example:
- "Add GUI view model summary formatting"
- "Fix median calculation for even counts"

## Tests
- Add or update unit tests when changing domain logic
- Keep tests deterministic (no time or random dependencies)
