# NIGHT ISLAND · 0.3 UI Refresh

A standalone WPF Dynamic Island-style desktop companion for Windows 10/11, built on .NET 8.

## What's included
- Redesigned dark-glass island with a soft accent glow.
- Separate full settings center with sidebar navigation: General, Appearance, Modules, Notifications, Advanced.
- Quick settings window accessible directly from the expanded island.
- Three visual themes: Obsidian, Violet, Frost.
- Adjustable island opacity and scale, glow and animation toggles.
- Module visibility settings for System and Notes.
- Local JSON settings and notes in `%APPDATA%\NIGHT ISLAND`.
- Existing Home, System monitor (CPU/RAM), and Notes modules.

## Build
Run on Windows with .NET 8 SDK:

```powershell
dotnet publish NightIsland.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false
```

Keep the complete `publish` directory together when launching the app.

## Notes
The startup-with-Windows option is currently a reserved preference; actual startup registration is intentionally not enabled yet. Notification and download switches are prepared for their future Windows services. The settings and note content stay local to the current Windows user profile.
