# Operations

## Observability
- No structured logging or metrics are included.
- Console output is the only feedback mechanism.

## Performance
- Intended for small in-memory datasets.
- No performance tuning is required for the current scope.

## Availability
- Desktop application; no server runtime.

## Backups and Data Retention
- No persistent storage.

## Suggested Enhancements (Optional)
- Add logging (Serilog or Microsoft.Extensions.Logging)
- Add configuration via appsettings.json
- Add data import/export (CSV)
