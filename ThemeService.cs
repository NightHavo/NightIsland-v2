using System.Windows.Media;
using NightIsland.Core;

namespace NightIsland.Services;

public sealed record IslandPalette(Color Capsule, Color Border, Color Accent, Color AccentSoft, Color Surface, Color SurfaceRaised, Color TextMuted);

public static class ThemeService
{
    public static IslandPalette Get(AppSettings settings) => settings.Theme switch
    {
        "Violet" => new IslandPalette(Color.FromRgb(17, 14, 25), Color.FromRgb(91, 70, 130), Color.FromRgb(196, 159, 255), Color.FromRgb(65, 47, 91), Color.FromRgb(22, 18, 31), Color.FromRgb(34, 27, 47), Color.FromRgb(165, 151, 184)),
        "Frost" => new IslandPalette(Color.FromRgb(13, 19, 26), Color.FromRgb(70, 111, 139), Color.FromRgb(133, 205, 255), Color.FromRgb(34, 67, 88), Color.FromRgb(17, 27, 37), Color.FromRgb(26, 42, 56), Color.FromRgb(145, 169, 188)),
        _ => new IslandPalette(Color.FromRgb(12, 12, 16), Color.FromRgb(63, 63, 76), Color.FromRgb(184, 162, 255), Color.FromRgb(55, 46, 76), Color.FromRgb(18, 18, 23), Color.FromRgb(29, 29, 36), Color.FromRgb(148, 148, 160))
    };
}
