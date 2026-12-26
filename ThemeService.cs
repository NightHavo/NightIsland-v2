
using System.Windows.Media;
using NightIsland.Core;

namespace NightIsland.Services;

public sealed record IslandPalette(
    Color Capsule,
    Color Border,
    Color Accent,
    Color AccentSoft,
    Color Surface,
    Color SurfaceRaised,
    Color TextMuted);

public static class ThemeService
{
    public static IslandPalette Get(AppSettings settings)
    {
        string theme = settings.Theme;

        return theme switch
        {
            "Standard" => new IslandPalette(
                Color.FromRgb(245, 246, 250),
                Color.FromRgb(210, 213, 222),
                Color.FromRgb(91, 83, 170),
                Color.FromRgb(224, 221, 247),
                Color.FromRgb(255, 255, 255),
                Color.FromRgb(235, 237, 244),
                Color.FromRgb(105, 108, 120)),

            "Midnight" => new IslandPalette(
                Color.FromRgb(5, 5, 7),
                Color.FromRgb(43, 43, 51),
                Color.FromRgb(165, 165, 180),
                Color.FromRgb(37, 37, 45),
                Color.FromRgb(12, 12, 15),
                Color.FromRgb(23, 23, 29),
                Color.FromRgb(135, 135, 148)),

            "Frost" => new IslandPalette(
                Color.FromRgb(13, 19, 26),
                Color.FromRgb(70, 111, 139),
                Color.FromRgb(133, 205, 255),
                Color.FromRgb(34, 67, 88),
                Color.FromRgb(17, 27, 37),
                Color.FromRgb(26, 42, 56),
                Color.FromRgb(145, 169, 188)),

            // Старые настройки Violet сохраняют совместимость.
            "Violet" or "Obsidian" => new IslandPalette(
                Color.FromRgb(12, 12, 16),
                Color.FromRgb(63, 63, 76),
                Color.FromRgb(184, 162, 255),
                Color.FromRgb(55, 46, 76),
                Color.FromRgb(18, 18, 23),
                Color.FromRgb(29, 29, 36),
                Color.FromRgb(148, 148, 160)),

            _ => new IslandPalette(
                Color.FromRgb(12, 12, 16),
                Color.FromRgb(63, 63, 76),
                Color.FromRgb(184, 162, 255),
                Color.FromRgb(55, 46, 76),
                Color.FromRgb(18, 18, 23),
                Color.FromRgb(29, 29, 36),
                Color.FromRgb(148, 148, 160))
        };
    }
}
