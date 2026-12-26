# NIGHT ISLAND 0.6

## Added
- Live media timeline with time labels and seek support when available from the player.
- Notification center and in-island toast UI using the Windows User Notification Listener API.
- Focus timer and Quick Launcher modules.
- Standard, Obsidian, Midnight and Frost themes.

## Improved
- Reworked the main island and navigation visual treatment.
- Smoothed media progress between session updates.
- Cached album artwork per track.
- Made Notes, Home, Focus and Launcher surfaces theme-aware.

## Platform requirements
- Notification listener: explicit user permission plus MSIX package identity and `userNotificationListener` manifest capability.
- Music: a player that publishes a Windows Global System Media Transport Controls session.
