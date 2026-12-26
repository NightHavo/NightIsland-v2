using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using NightIsland.Core;
using NightIsland.Modules;
using NightIsland.Services;

namespace NightIsland;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly AppSettings _settings;
    private readonly ModuleRegistry _registry = new();
    private bool _expanded;
    private string _activeModule = "home";
    private QuickSettingsWindow? _quickSettings;
    private readonly Popup _notificationPopup;
    private readonly TextBlock _notificationTitle;
    private readonly TextBlock _notificationBody;
    private readonly DispatcherTimer _notificationTimer = new() { Interval = TimeSpan.FromSeconds(5) };
    private const double CompactHeight = 58, ExpandedHeight = 452, CompactWidth = 318, ExpandedWidth = 730;

    public MainWindow()
    {
        InitializeComponent();
        _settings = AppSettings.Load();
        _registry.Register(new HomeModule());
        _registry.Register(new SystemModule());
        _registry.Register(new NotesModule());
        _registry.Register(new MediaModule());
        _registry.Register(new FocusModule());
        _registry.Register(new QuickLauncherModule());
        _registry.Register(new NotificationsModule());

        _notificationTitle = new TextBlock { FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, TextTrimming = TextTrimming.CharacterEllipsis };
        _notificationBody = new TextBlock { FontSize = 10, Foreground = new SolidColorBrush(Color.FromRgb(175, 171, 186)), TextWrapping = TextWrapping.Wrap, MaxWidth = 360, MaxHeight = 54, Margin = new Thickness(0, 4, 0, 0) };
        var toastContent = new StackPanel();
        toastContent.Children.Add(new TextBlock { Text = "WINDOWS NOTIFICATION", FontSize = 8, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(184, 162, 255)), Margin = new Thickness(0, 0, 0, 5) });
        toastContent.Children.Add(_notificationTitle);
        toastContent.Children.Add(_notificationBody);
        _notificationPopup = new Popup
        {
            PlacementTarget = Capsule, Placement = PlacementMode.Bottom, VerticalOffset = 10,
            AllowsTransparency = true, StaysOpen = true, PopupAnimation = System.Windows.Controls.Primitives.PopupAnimation.Fade,
            Child = new Border { Width = 390, Background = new SolidColorBrush(Color.FromRgb(22, 21, 29)), BorderBrush = new SolidColorBrush(Color.FromRgb(75, 65, 96)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(15), Padding = new Thickness(16), Child = toastContent, Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 24, ShadowDepth = 3, Opacity = 0.35, Color = Colors.Black } }
        };
        NotificationService.Shared.NotificationReceived += OnNotificationReceived;
        _notificationTimer.Tick += (_, _) => { _notificationTimer.Stop(); _notificationPopup.IsOpen = false; };
        _ = NotificationService.Shared.StartAsync();

        ApplySettings();
        BuildNavigation();
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Top = 7;
        UpdateClock();
        if (_settings.StartExpanded) SetExpanded(true, false);
    }

    private void UpdateClock()
    {
        var now = DateTime.Now;
        Clock.Text = now.ToString("HH:mm");
        ExpandedClock.Text = now.ToString("dddd, dd MMMM · HH:mm", CultureInfo.GetCultureInfo("ru-RU"));
        try
        {
            var lang = InputLanguageManager.Current.CurrentInputLanguage?.TwoLetterISOLanguageName.ToUpperInvariant();
            LayoutText.Text = string.IsNullOrWhiteSpace(lang) ? "—" : lang;
        }
        catch { LayoutText.Text = "—"; }
        LayoutText.Visibility = _settings.ShowKeyboardLayout ? Visibility.Visible : Visibility.Collapsed;
        Clock.Visibility = _settings.ShowClock ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ApplySettings()
    {
        Topmost = _settings.AlwaysOnTop;
        Capsule.LayoutTransform = new ScaleTransform(_settings.IslandScale, _settings.IslandScale);
        var palette = ThemeService.Get(_settings);
        ModuleUi.SetPalette(palette, _settings.Theme == "Standard");
        Capsule.Background = new SolidColorBrush(Color.FromArgb((byte)Math.Clamp(_settings.IslandOpacity / 100 * 255, 0, 255), palette.Capsule.R, palette.Capsule.G, palette.Capsule.B));
        Capsule.BorderBrush = new SolidColorBrush(palette.Border);
        var mainText = _settings.Theme == "Standard" ? new SolidColorBrush(Color.FromRgb(30, 30, 40)) : Brushes.White;
        BrandText.Foreground = mainText;
        ExpandedBrandText.Foreground = mainText;
        ControlCenterLabel.Foreground = new SolidColorBrush(palette.TextMuted);
        ExpandedClock.Foreground = new SolidColorBrush(palette.Accent);
        StatusDot.Fill = new SolidColorBrush(palette.Accent);
        LayoutText.Foreground = new SolidColorBrush(palette.Accent);
        CapsuleShadow.Color = palette.Accent;
        CapsuleShadow.Opacity = _settings.GlowEnabled ? 0.22 : 0;
        UpdateClock();
    }

    private void BuildNavigation()
    {
        Navigation.Children.Clear();
        foreach (var module in _registry.All)
        {
            if (module.Info.Id == "system" && !_settings.ShowSystemModule) continue;
            if (module.Info.Id == "notes" && !_settings.ShowNotesModule) continue;
            if (module.Info.Id == "music" && !_settings.ShowMusicModule) continue;
            if (module.Info.Id == "notifications" && !_settings.ShowNotifications) continue;
            if (module.Info.Id == "focus" && !_settings.ShowFocusModule) continue;
            if (module.Info.Id == "launcher" && !_settings.ShowQuickLauncherModule) continue;
            var button = new Button
            {
                Content = module.Info.Symbol + "    " + module.Info.Title,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 0, 0, 7), Padding = new Thickness(12, 11, 8, 11),
                Background = new SolidColorBrush(module.Info.Id == _activeModule ? Color.FromRgb(55,46,76) : Color.FromRgb(25,25,31)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(48,48,58))
            };
            string id = module.Info.Id;
            button.Click += (_, _) => ShowModule(id);
            Navigation.Children.Add(button);
        }
        if (!_registry.TryGet(_activeModule, out _) || (_activeModule == "system" && !_settings.ShowSystemModule) || (_activeModule == "notes" && !_settings.ShowNotesModule) || (_activeModule == "music" && !_settings.ShowMusicModule) || (_activeModule == "notifications" && !_settings.ShowNotifications) || (_activeModule == "focus" && !_settings.ShowFocusModule) || (_activeModule == "launcher" && !_settings.ShowQuickLauncherModule)) _activeModule = "home";
        ShowModule(_activeModule);
    }

    private void ShowModule(string id)
    {
        if (!_registry.TryGet(id, out var module)) return;
        if (id == "system" && !_settings.ShowSystemModule || id == "notes" && !_settings.ShowNotesModule || id == "music" && !_settings.ShowMusicModule || id == "notifications" && !_settings.ShowNotifications || id == "focus" && !_settings.ShowFocusModule || id == "launcher" && !_settings.ShowQuickLauncherModule)
        {
            id = "home";
            if (!_registry.TryGet(id, out module)) return;
        }
        _activeModule = id;
        ModuleContent.Content = module.CreateView(_settings, SaveSettings);
        foreach (Button button in Navigation.Children)
        {
            string label = module.Info.Symbol + "    " + module.Info.Title;
            button.Background = new SolidColorBrush(button.Content?.ToString() == label ? Color.FromRgb(55,46,76) : Color.FromRgb(25,25,31));
        }
    }

    private void SaveSettings() { try { _settings.Save(); } catch { } }

    private void OnNotificationReceived(IslandNotification item)
    {
        if (!_settings.ShowNotifications) return;
        Dispatcher.BeginInvoke(new Action(() =>
        {
            _notificationTitle.Text = string.IsNullOrWhiteSpace(item.Title) ? item.AppName : item.Title;
            _notificationBody.Text = string.IsNullOrWhiteSpace(item.Message) ? item.AppName : item.AppName + " · " + item.Message;
            _notificationPopup.IsOpen = true;
            _notificationTimer.Stop();
            _notificationTimer.Start();
        }));
    }

    private void Capsule_Click(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && FindParent<Button>(source) is not null) return;
        SetExpanded(!_expanded, true);
    }

    private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
    {
        DependencyObject? parent = VisualTreeHelper.GetParent(child);
        while (parent is not null) { if (parent is T result) return result; parent = VisualTreeHelper.GetParent(parent); }
        return null;
    }

    private void SetExpanded(bool value, bool animate)
    {
        _expanded = value;
        Width = 780;
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        ExpandedView.Visibility = Visibility.Visible;
        CompactView.Visibility = Visibility.Visible;
        double height = value ? ExpandedHeight : CompactHeight;
        double width = value ? ExpandedWidth : CompactWidth;
        double windowHeight = value ? ExpandedHeight + 10 : 66;
        if (!animate || !_settings.Animations)
        {
            Height = windowHeight; Capsule.Height = height; Capsule.Width = width;
            ExpandedView.Opacity = value ? 1 : 0; ExpandedView.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
            CompactView.Visibility = value ? Visibility.Collapsed : Visibility.Visible;
            return;
        }
        if (value) { ExpandedView.Visibility = Visibility.Visible; ExpandedView.Opacity = 0; CompactView.Visibility = Visibility.Collapsed; }
        else { CompactView.Visibility = Visibility.Visible; ExpandedView.Visibility = Visibility.Visible; }
        Animate(this, HeightProperty, windowHeight);
        Animate(Capsule, FrameworkElement.HeightProperty, height);
        Animate(Capsule, FrameworkElement.WidthProperty, width);
        var fade = new DoubleAnimation(value ? 0 : 1, value ? 1 : 0, TimeSpan.FromMilliseconds(300)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut } };
        if (!value) fade.Completed += (_, _) => ExpandedView.Visibility = Visibility.Collapsed;
        ExpandedView.BeginAnimation(OpacityProperty, fade);
    }

    private static void Animate(FrameworkElement element, DependencyProperty property, double target)
    {
        double current = property == FrameworkElement.HeightProperty ? element.ActualHeight : element.ActualWidth;
        element.BeginAnimation(property, new DoubleAnimation(current, target, TimeSpan.FromMilliseconds(360)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut } });
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true) { ApplySettings(); SaveSettings(); BuildNavigation(); }
    }

    private void QuickSettings_Click(object sender, RoutedEventArgs e)
    {
        if (_quickSettings is { IsVisible: true }) { _quickSettings.Activate(); return; }
        _quickSettings = new QuickSettingsWindow(_settings, () => { ApplySettings(); SaveSettings(); ShowModule(_activeModule); }) { Owner = this };
        _quickSettings.Closed += (_, _) => _quickSettings = null;
        _quickSettings.Show();
    }

    private void Window_Deactivated(object sender, EventArgs e) { }

    protected override void OnClosed(EventArgs e)
    {
        _clockTimer.Stop();
        _notificationTimer.Stop();
        _notificationPopup.IsOpen = false;
        NotificationService.Shared.NotificationReceived -= OnNotificationReceived;
        NotificationService.Shared.Stop();
        _quickSettings?.Close();
        base.OnClosed(e);
    }
}
