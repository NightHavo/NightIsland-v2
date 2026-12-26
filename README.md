# NIGHT ISLAND v0.4

NIGHT ISLAND is a compact WPF desktop companion for Windows.

## v0.4
- Windows Media Session integration: current track, artist, album art, playback state, timeline, play/pause, previous and next.
- New Music module, configurable from Settings → Modules.
- Refined Home dashboard and theme-aware accent styling.
- Battery status in the System module on devices that expose a battery.
- Preserves local settings in `%APPDATA%\NIGHT ISLAND\settings.json`.
- Keeps `StartupUri="MainWindow.xaml"` so WPF opens the island on launch.

## Build
The GitHub Actions workflow publishes a self-contained Windows x64 build. Download the complete `NIGHT-ISLAND-v0.4` artifact, not only the EXE, because the project is published with `PublishSingleFile=false`.

## Notes
Music controls use the Windows Global System Media Transport Controls API. A player must publish a Windows media session for its track and controls to appear. Availability of album art and skip controls depends on the player.
