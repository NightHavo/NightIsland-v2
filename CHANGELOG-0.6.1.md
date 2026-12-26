# v0.6.1 — High-contrast rebuild candidate

- Rebuilt the island shell layout with stronger visual hierarchy and fully opaque panel surfaces.
- Raised default shell opacity to 100%; opacity adjustment now stays between 92% and 100% to preserve readability.
- Corrected Windows/.NET targeting by using the .NET 8 Windows TFM and removing the mismatched Windows SDK Contracts 26100 package.
- Preserved the existing code-behind element names and event handlers.
- Documented features that still require MSIX packaging or future implementation instead of presenting them as complete.
