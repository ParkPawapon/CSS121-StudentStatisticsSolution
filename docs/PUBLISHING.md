# Publishing

## Self-contained Single-file (recommended)

### macOS (Apple Silicon)
- `dotnet publish StudentStatisticsGui -c Release -r osx-arm64 --self-contained true /p:PublishSingleFile=true`

### macOS (Intel)
- `dotnet publish StudentStatisticsGui -c Release -r osx-x64 --self-contained true /p:PublishSingleFile=true`

### Windows
- `dotnet publish StudentStatisticsGui -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true`

### Linux
- `dotnet publish StudentStatisticsGui -c Release -r linux-x64 --self-contained true /p:PublishSingleFile=true`

Output is written under:
- `StudentStatisticsGui/bin/Release/net9.0/<rid>/publish/`

## Console App
If you want a console-only executable:
- `dotnet publish StudentStatisticsApp -c Release -r <rid> --self-contained true /p:PublishSingleFile=true`
