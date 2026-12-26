# NIGHT ISLAND v0.6.1 — high-contrast rebuild candidate

Windows 10/11 x64 desktop companion built with WPF and .NET 8. This package is a source candidate, not a verified release binary.

## What is included

- Reworked, high-contrast island shell and expanded control-center layout. The shell and content surfaces are opaque by default to prevent the washed-out look in the previous preview.
- Four themes: Standard, Obsidian, Midnight and Frost. Legacy `Violet` settings map to Obsidian.
- Windows media-session integration: track metadata, artwork, play/pause, previous/next, timeline and seek when the active player exposes those controls.
- CPU/memory view, local notes, focus timer and quick launcher.
- Notification center integration using Windows `UserNotificationListener`. Windows access is permission- and package-identity-dependent; this unpackaged EXE workflow does not guarantee notification capture.
- Local settings stored in `%APPDATA%\NIGHT ISLAND`.

## Build

The project targets `net8.0-windows10.0.19041.0`. WinRT APIs are resolved through the Windows TFM; the mismatched `Microsoft.Windows.SDK.Contracts 10.0.26100.x` package has been removed. See Microsoft's [Windows Runtime desktop-app guidance](https://learn.microsoft.com/windows/apps/desktop/modernize/winrt-apis-desktop-apps).

GitHub Actions: run the workflow **Build NIGHT ISLAND v0.6** and download the complete artifact folder. Do not copy only the EXE: the publish is not single-file.

Local build (Windows with .NET 8 SDK):

```powershell
dotnet publish NightIsland.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false
```

## Known limitations — stated plainly

- This archive has been structurally checked (ZIP integrity, XAML/XML parsing and project metadata), but it has **not** been compiled or run in this environment because the .NET SDK and Windows runtime are unavailable here. The first GitHub Actions build is still required.
- System notification reading may require MSIX packaging, package identity, and explicit user consent. The included workflow publishes an unpackaged folder, so do not assume this feature is active in that build.
- Browser/Steam download progress, USB/Bluetooth event capture, per-app volume and automatic startup registration are not implemented in this candidate.
- A media player must publish a Windows media session for metadata and controls to appear.

## Safe upgrade

Keep a copy of your current working project and settings before replacing files. This ZIP is based on the previously supplied v0.6 source snapshot, not a live checkout of your GitHub repository.
