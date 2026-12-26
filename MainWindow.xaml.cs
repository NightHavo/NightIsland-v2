
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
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
    private readonly DispatcherTimer _clockTimer = new()
    {
        Interval = TimeSpan.FromSeconds(1)
    };

    private readonly AppSettings _settings;
    private readonly ModuleRegistry _registry = new();

    private bool _expanded;
    private string _activeModule = "home";
    private QuickSettingsWindow? _quickSettings;

    private const double CompactHeight = 58;
    private const double ExpandedHeight = 452;
    private const double CompactWidth = 318;
    private const double ExpandedWidth = 730;

    private bool IsLightTheme =>
        _settings.Theme == "Standard";

    private Brush MainTextBrush =>
        IsLightTheme
            ? new SolidColorBrush(Color.FromRgb(30, 30, 40))
            : Brushes.White;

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

        if (_settings.StartExpanded)
            SetExpanded(true, false);
    }

    private void UpdateClock()
    {
        var now = DateTime.Now;

        Clock.Text = now.ToString("HH:mm");

        ExpandedClock.Text = now.ToString(
            "dddd, dd MMMM · HH:mm",
            CultureInfo.GetCultureInfo("ru-RU"));

        try
        {
            var lang = InputLanguageManager.Current
                .CurrentInputLanguage?
                .TwoLetterISOLanguageName
                .ToUpperInvariant();

            LayoutText.Text = string.IsNullOrWhiteSpace(lang)
                ? "—"
                : lang;
        }
        catch
        {
            LayoutText.Text = "—";
        }

        LayoutText.Visibility = _settings.ShowKeyboardLayout
            ? Visibility.Visible
            : Visibility.Collapsed;

        Clock.Visibility = _settings.ShowClock
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    
private void ApplySettings()
{
    Topmost = _settings.AlwaysOnTop;

    Capsule.LayoutTransform = new ScaleTransform(
        _settings.IslandScale,
        _settings.IslandScale);

    var palette = ThemeService.Get(_settings);
    ModuleUi.SetPalette(palette, IsLightTheme);

    var mainText = IsLightTheme
        ? new SolidColorBrush(Color.FromRgb(30, 30, 40))
        : Brushes.White;

    var mutedText = new SolidColorBrush(palette.TextMuted);
    var accent = new SolidColorBrush(palette.Accent);

    Capsule.Background = new SolidColorBrush(
        Color.FromArgb(
            (byte)Math.Clamp(
                _settings.IslandOpacity / 100 * 255,
                0,
                255),
            palette.Capsule.R,
            palette.Capsule.G,
            palette.Capsule.B));

    Capsule.BorderBrush = new SolidColorBrush(palette.Border);

    StatusDot.Fill = accent;
    LayoutText.Foreground = accent;
    Clock.Foreground = mainText;

    ExpandedStatusDot.Fill = accent;
    ExpandedTitle.Foreground = mainText;
    ControlCenterLabel.Foreground = mutedText;
    ExpandedClock.Foreground = accent;

    ModulePanel.Background = new SolidColorBrush(palette.Surface);
    ModulePanel.BorderBrush = new SolidColorBrush(palette.Border);

    CapsuleShadow.Color = palette.Accent;
    CapsuleShadow.Opacity =
        _settings.GlowEnabled && _settings.Theme != "Midnight"
            ? 0.22
            : 0;

    ApplyNavigationStyles();
    UpdateClock();
}


    private bool IsModuleEnabled(string id)
    {
        return id switch
        {
            "system" => _settings.ShowSystemModule,
            "notes" => _settings.ShowNotesModule,
            "music" => _settings.ShowMusicModule,
            "focus" => _settings.ShowFocusModule,
            "launcher" => _settings.ShowQuickLauncherModule,
            _ => true
        };
    }

    private void BuildNavigation()
    {
        Navigation.Children.Clear();

        foreach (var module in _registry.All)
        {
            if (!IsModuleEnabled(module.Info.Id))
                continue;

            var button = new Button
            {
                Tag = module.Info.Id,
                Content = module.Info.Symbol + "    " + module.Info.Title,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 0, 0, 7),
                Padding = new Thickness(12, 11, 8, 11),
                Foreground = MainTextBrush,
                BorderThickness = new Thickness(1)
            };

            string id = module.Info.Id;

            button.Click += (_, _) => ShowModule(id);

            Navigation.Children.Add(button);
        }

        if (!IsModuleEnabled(_activeModule) ||
            !_registry.TryGet(_activeModule, out _))
        {
            _activeModule = "home";
        }

        ShowModule(_activeModule);
        ApplyNavigationStyles();
    }

    private void ApplyNavigationStyles()
    {
        var palette = ThemeService.Get(_settings);

        foreach (Button button in Navigation.Children)
        {
            bool selected = button.Tag?.ToString() == _activeModule;

            button.Background = new SolidColorBrush(
                selected ? palette.AccentSoft : palette.SurfaceRaised);

            button.BorderBrush = new SolidColorBrush(palette.Border);
            button.Foreground = MainTextBrush;
        }
    }

    private void ShowModule(string id)
    {
        if (!IsModuleEnabled(id))
            return;

        if (!_registry.TryGet(id, out var module))
            return;

        _activeModule = id;

        ModuleContent.Content = module.CreateView(
            _settings,
            SaveSettings);

        ApplyNavigationStyles();
    }

    private void SaveSettings()
    {
        try
        {
            _settings.Save();
        }
        catch
        {
        }
    }

    private void Capsule_Click(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            FindParent<Button>(source) is not null)
        {
            return;
        }

        SetExpanded(!_expanded, true);
    }

    private static T? FindParent<T>(DependencyObject child)
        where T : DependencyObject
    {
        DependencyObject? parent = VisualTreeHelper.GetParent(child);

        while (parent is not null)
        {
            if (parent is T result)
                return result;

            parent = VisualTreeHelper.GetParent(parent);
        }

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
            Height = windowHeight;

            Capsule.Height = height;
            Capsule.Width = width;

            ExpandedView.Opacity = value ? 1 : 0;

            ExpandedView.Visibility = value
                ? Visibility.Visible
                : Visibility.Collapsed;

            CompactView.Visibility = value
                ? Visibility.Collapsed
                : Visibility.Visible;

            return;
        }

        if (value)
        {
            ExpandedView.Visibility = Visibility.Visible;
            ExpandedView.Opacity = 0;
            CompactView.Visibility = Visibility.Collapsed;
        }
        else
        {
            CompactView.Visibility = Visibility.Visible;
            ExpandedView.Visibility = Visibility.Visible;
        }

        Animate(this, HeightProperty, windowHeight);
        Animate(Capsule, FrameworkElement.HeightProperty, height);
        Animate(Capsule, FrameworkElement.WidthProperty, width);

        var fade = new DoubleAnimation(
            value ? 0 : 1,
            value ? 1 : 0,
            TimeSpan.FromMilliseconds(300))
        {
            EasingFunction = new QuadraticEase
            {
                EasingMode = EasingMode.EaseInOut
            }
        };

        if (!value)
        {
            fade.Completed += (_, _) =>
                ExpandedView.Visibility = Visibility.Collapsed;
        }

        ExpandedView.BeginAnimation(OpacityProperty, fade);
    }

    private static void Animate(
        FrameworkElement element,
        DependencyProperty property,
        double target)
    {
        double current = property == FrameworkElement.HeightProperty
            ? element.ActualHeight
            : element.ActualWidth;

        element.BeginAnimation(
            property,
            new DoubleAnimation(
                current,
                target,
                TimeSpan.FromMilliseconds(360))
            {
                EasingFunction = new QuadraticEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            });
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings)
        {
            Owner = this
        };

        if (window.ShowDialog() == true)
        {
            ApplySettings();
            SaveSettings();
            BuildNavigation();
        }
    }

    private void QuickSettings_Click(object sender, RoutedEventArgs e)
    {
        if (_quickSettings is { IsVisible: true })
        {
            _quickSettings.Activate();
            
private void QuickSettings_Click(object sender, RoutedEventArgs e)
{
    if (_quickSettings is { IsVisible: true })
    {
        _quickSettings.Activate();
        return;
    }

    _quickSettings = new QuickSettingsWindow(
        _settings,
        () =>
        {
            ApplySettings();
            SaveSettings();

            // Пересоздаём активный модуль с новой палитрой.
            ShowModule(_activeModule);
        })
    {
        Owner = this
    };

    _quickSettings.Closed += (_, _) => _quickSettings = null;

    _quickSettings.Show();
}


    private void Window_Deactivated(object sender, EventArgs e)
    {
    }

    protected override void OnClosed(EventArgs e)
    {
        _clockTimer.Stop();
        _quickSettings?.Close();

        base.OnClosed(e);
    }
}
