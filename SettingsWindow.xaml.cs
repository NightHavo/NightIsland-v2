
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NightIsland.Core;

namespace NightIsland;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;
    private readonly List<(Button Button, FrameworkElement Page)> _pages;
    private string _selectedTheme = "Obsidian";

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;

        _pages = new()
        {
            (GeneralNav, GeneralPage),
            (AppearanceNav, AppearancePage),
            (ModulesNav, ModulesPage),
            (NotificationsNav, NotificationsPage),
            (AdvancedNav, AdvancedPage)
        };

        LoadValues();
        ShowPage(GeneralPage, GeneralNav);

        OpacitySlider.ValueChanged += (_, _) =>
            OpacityValue.Text = $"{OpacitySlider.Value:0}%";

        ScaleSlider.ValueChanged += (_, _) =>
            ScaleValue.Text = $"{ScaleSlider.Value * 100:0}%";
    }

    private void LoadValues()
    {
        AlwaysOnTopCheck.IsChecked = _settings.AlwaysOnTop;
        StartExpandedCheck.IsChecked = _settings.StartExpanded;
        AnimationsCheck.IsChecked = _settings.Animations;
        LaunchAtStartupCheck.IsChecked = _settings.LaunchAtStartup;
        ShowClockCheck.IsChecked = _settings.ShowClock;
        ShowLayoutCheck.IsChecked = _settings.ShowKeyboardLayout;
        GlowCheck.IsChecked = _settings.GlowEnabled;

        OpacitySlider.Value = _settings.IslandOpacity;
        ScaleSlider.Value = _settings.IslandScale;

        SystemModuleCheck.IsChecked = _settings.ShowSystemModule;
        NotesModuleCheck.IsChecked = _settings.ShowNotesModule;
        MusicModuleCheck.IsChecked = _settings.ShowMusicModule;

        QuickLauncherModuleCheck.IsChecked =
            _settings.ShowQuickLauncherModule;

        FocusModuleCheck.IsChecked =
            _settings.ShowFocusModule;

        NotificationsCheck.IsChecked = _settings.ShowNotifications;
        DownloadsCheck.IsChecked = _settings.ShowDownloadStatus;

        // Совместимость со старой темой Violet.
        _selectedTheme = _settings.Theme == "Violet"
            ? "Obsidian"
            : _settings.Theme;

        if (_selectedTheme is not ("Standard" or "Obsidian" or "Midnight" or "Frost"))
            _selectedTheme = "Obsidian";

        StandardRadio.IsChecked = _selectedTheme == "Standard";
        ObsidianRadio.IsChecked = _selectedTheme == "Obsidian";
        MidnightRadio.IsChecked = _selectedTheme == "Midnight";
        FrostRadio.IsChecked = _selectedTheme == "Frost";

        OpacityValue.Text = $"{OpacitySlider.Value:0}%";
        ScaleValue.Text = $"{ScaleSlider.Value * 100:0}%";
    }

    private void ShowPage(FrameworkElement page, Button active)
    {
        foreach (var item in _pages)
        {
            item.Page.Visibility =
                item.Page == page ? Visibility.Visible : Visibility.Collapsed;

            item.Button.Background =
                item.Button == active
                    ? new SolidColorBrush(Color.FromRgb(52, 43, 71))
                    : Brushes.Transparent;

            item.Button.BorderBrush =
                item.Button == active
                    ? new SolidColorBrush(Color.FromRgb(75, 62, 101))
                    : Brushes.Transparent;
        }
    }

    private void General_Click(object sender, RoutedEventArgs e) =>
        ShowPage(GeneralPage, GeneralNav);

    private void Appearance_Click(object sender, RoutedEventArgs e) =>
        ShowPage(AppearancePage, AppearanceNav);

    private void Modules_Click(object sender, RoutedEventArgs e) =>
        ShowPage(ModulesPage, ModulesNav);

    private void Notifications_Click(object sender, RoutedEventArgs e) =>
        ShowPage(NotificationsPage, NotificationsNav);

    private void Advanced_Click(object sender, RoutedEventArgs e) =>
        ShowPage(AdvancedPage, AdvancedNav);

    private void Theme_Changed(object sender, RoutedEventArgs e)
    {
        if (StandardRadio.IsChecked == true)
            _selectedTheme = "Standard";
        else if (ObsidianRadio.IsChecked == true)
            _selectedTheme = "Obsidian";
        else if (MidnightRadio.IsChecked == true)
            _selectedTheme = "Midnight";
        else if (FrostRadio.IsChecked == true)
            _selectedTheme = "Frost";
    }

    private void OpenDataFolder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(
                "explorer.exe",
                AppSettings.FolderPath)
            {
                UseShellExecute = true
            });
        }
        catch
        {
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _settings.AlwaysOnTop = AlwaysOnTopCheck.IsChecked == true;
        _settings.StartExpanded = StartExpandedCheck.IsChecked == true;
        _settings.Animations = AnimationsCheck.IsChecked == true;
        _settings.LaunchAtStartup = LaunchAtStartupCheck.IsChecked == true;
        _settings.ShowClock = ShowClockCheck.IsChecked == true;
        _settings.ShowKeyboardLayout = ShowLayoutCheck.IsChecked == true;
        _settings.GlowEnabled = GlowCheck.IsChecked == true;

        _settings.IslandOpacity = OpacitySlider.Value;
        _settings.IslandScale = ScaleSlider.Value;
        _settings.Theme = _selectedTheme;

        _settings.ShowSystemModule = SystemModuleCheck.IsChecked == true;
        _settings.ShowNotesModule = NotesModuleCheck.IsChecked == true;
        _settings.ShowMusicModule = MusicModuleCheck.IsChecked == true;

        _settings.ShowQuickLauncherModule =
            QuickLauncherModuleCheck.IsChecked == true;

        _settings.ShowFocusModule =
            FocusModuleCheck.IsChecked == true;

        _settings.ShowNotifications = NotificationsCheck.IsChecked == true;
        _settings.ShowDownloadStatus = DownloadsCheck.IsChecked == true;

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
