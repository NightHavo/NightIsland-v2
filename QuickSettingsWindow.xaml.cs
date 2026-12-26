
using System.Windows;
using NightIsland.Core;

namespace NightIsland;

public partial class QuickSettingsWindow : Window
{
    private readonly AppSettings _settings;
    private readonly Action _changed;
    private bool _loading = true;

    public QuickSettingsWindow(AppSettings settings, Action changed)
    {
        InitializeComponent();

        _settings = settings;
        _changed = changed;

        TopmostCheck.IsChecked = settings.AlwaysOnTop;
        ClockCheck.IsChecked = settings.ShowClock;
        LayoutCheck.IsChecked = settings.ShowKeyboardLayout;
        GlowCheck.IsChecked = settings.GlowEnabled;
        AnimationsCheck.IsChecked = settings.Animations;

        // Совместимость со старой темой Violet.
        string theme = settings.Theme == "Violet"
            ? "Obsidian"
            : settings.Theme;

        if (theme is not ("Standard" or "Obsidian" or "Midnight" or "Frost"))
            theme = "Obsidian";

        StandardRadio.IsChecked = theme == "Standard";
        ObsidianRadio.IsChecked = theme == "Obsidian";
        MidnightRadio.IsChecked = theme == "Midnight";
        FrostRadio.IsChecked = theme == "Frost";

        _loading = false;
    }

    private void QuickChanged(object sender, RoutedEventArgs e)
    {
        if (_loading)
            return;

        _settings.AlwaysOnTop = TopmostCheck.IsChecked == true;
        _settings.ShowClock = ClockCheck.IsChecked == true;
        _settings.ShowKeyboardLayout = LayoutCheck.IsChecked == true;
        _settings.GlowEnabled = GlowCheck.IsChecked == true;
        _settings.Animations = AnimationsCheck.IsChecked == true;

        if (StandardRadio.IsChecked == true)
            _settings.Theme = "Standard";
        else if (ObsidianRadio.IsChecked == true)
            _settings.Theme = "Obsidian";
        else if (MidnightRadio.IsChecked == true)
            _settings.Theme = "Midnight";
        else if (FrostRadio.IsChecked == true)
            _settings.Theme = "Frost";

        try
        {
            _settings.Save();
        }
        catch
        {
        }

        _changed();
    }

    private void OpenSettings_Click(object sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow(_settings)
        {
            Owner = Owner
        };

        if (settingsWindow.ShowDialog() == true)
            _changed();

        Close();
    }
}
