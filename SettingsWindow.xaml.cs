using System.Windows;
using NightIsland.Core;

namespace NightIsland;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;
    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;
        AlwaysOnTopCheck.IsChecked = settings.AlwaysOnTop;
        AnimationsCheck.IsChecked = settings.Animations;
        ShowClockCheck.IsChecked = settings.ShowClock;
        ShowLayoutCheck.IsChecked = settings.ShowKeyboardLayout;
        StartExpandedCheck.IsChecked = settings.StartExpanded;
        ScaleSlider.Value = settings.IslandScale;
    }
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _settings.AlwaysOnTop = AlwaysOnTopCheck.IsChecked == true;
        _settings.Animations = AnimationsCheck.IsChecked == true;
        _settings.ShowClock = ShowClockCheck.IsChecked == true;
        _settings.ShowKeyboardLayout = ShowLayoutCheck.IsChecked == true;
        _settings.StartExpanded = StartExpandedCheck.IsChecked == true;
        _settings.IslandScale = ScaleSlider.Value;
        DialogResult = true;
        Close();
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
}
