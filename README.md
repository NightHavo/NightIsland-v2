# NIGHT ISLAND

A standalone WPF Dynamic Island-style desktop utility for Windows 10/11, built on .NET 8.

## Current foundation
- Animated compact/expanded island shell.
- Modular registry (`IIslandModule`) for independent feature pages.
- Home, System monitor (CPU/RAM), and local Notes modules.
- Separate settings window.
- JSON settings stored in `%APPDATA%\NIGHT ISLAND\settings.json`.
- GitHub Actions workflow for self-contained x64 publishing.

## Build
Run on Windows with .NET 8 SDK:

```powershell
dotnet publish NightIsland.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false
```

Keep the complete `publish` directory together when launching the app.

## Architecture
- `Core`: settings persistence and module contracts/registry.
- `Modules`: independent UI modules.
- `Services`: Windows integrations and system data.
- `MainWindow`: capsule shell and module navigation.

Settings and notes are stored locally in the current Windows user profile. Nothing is uploaded.
