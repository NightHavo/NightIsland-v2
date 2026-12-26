
using System.Windows;

namespace NightIsland;

public partial class SettingsWindow : Window
{
    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();

        AlwaysOnTopCheck.IsChecked = settings.AlwaysOnTop;
        AnimationsCheck.IsChecked = settings.Animations;
        ShowClockCheck.IsChecked = settings.ShowClock;
    }

    private void Save_Click(
        object sender,
        RoutedEventArgs e)
    {
        var settings = new AppSettings
        {
            AlwaysOnTop = AlwaysOnTopCheck.IsChecked == true,
            Animations = AnimationsCheck.IsChecked == true,
            ShowClock = ShowClockCheck.IsChecked == true
        };

        SettingsStore.Save(settings);

        Close();
    }
}
