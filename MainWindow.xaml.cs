using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using NightIsland.Core;
using NightIsland.Modules;

namespace NightIsland;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly AppSettings _settings;
    private readonly ModuleRegistry _registry = new();
    private bool _expanded;
    private string _activeModule = "home";
    private const double CompactHeight = 56, ExpandedHeight = 440, CompactWidth = 310, ExpandedWidth = 720;

    public MainWindow()
    {
        InitializeComponent();
        _settings = AppSettings.Load();
        Topmost = _settings.AlwaysOnTop;
        Capsule.LayoutTransform = new ScaleTransform(_settings.IslandScale, _settings.IslandScale);
        _registry.Register(new HomeModule());
        _registry.Register(new SystemModule());
        _registry.Register(new NotesModule());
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

    private void BuildNavigation()
    {
        Navigation.Children.Clear();
        foreach (var module in _registry.All)
        {
            var button = new Button
            {
                Content = module.Info.Symbol + "   " + module.Info.Title,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 0, 0, 7),
                Padding = new Thickness(11, 10, 8, 10),
                Background = module.Info.Id == _activeModule ? new SolidColorBrush(Color.FromRgb(54,46,72)) : new SolidColorBrush(Color.FromRgb(25,25,30)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(48,48,57))
            };
            string id = module.Info.Id;
            button.Click += (_, _) => ShowModule(id);
            Navigation.Children.Add(button);
        }
        ShowModule(_activeModule);
    }

    private void ShowModule(string id)
    {
        if (!_registry.TryGet(id, out var module)) return;
        _activeModule = id;
        ModuleContent.Content = module.CreateView(_settings, SaveSettings);
        foreach (Button button in Navigation.Children)
        {
            string label = module.Info.Symbol + "   " + module.Info.Title;
            button.Background = button.Content?.ToString() == label
                ? new SolidColorBrush(Color.FromRgb(54,46,72))
                : new SolidColorBrush(Color.FromRgb(25,25,30));
        }
    }

    private void SaveSettings() { try { _settings.Save(); } catch { } }

    private void Capsule_Click(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && FindParent<Button>(source) is not null) return;
        SetExpanded(!_expanded, true);
    }

    private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
    {
        DependencyObject? parent = VisualTreeHelper.GetParent(child);
        while (parent is not null)
        {
            if (parent is T result) return result;
            parent = VisualTreeHelper.GetParent(parent);
        }
        return null;
    }

    private void SetExpanded(bool value, bool animate)
    {
        _expanded = value;
        Width = value ? 760 : 430;
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        ExpandedView.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
        CompactView.Visibility = value ? Visibility.Collapsed : Visibility.Visible;
        double height = value ? ExpandedHeight : CompactHeight;
        double width = value ? ExpandedWidth : CompactWidth;
        double windowHeight = value ? ExpandedHeight + 10 : 66;
        if (!animate || !_settings.Animations)
        {
            Height = windowHeight; Width = 760;
            Capsule.Height = height; Capsule.Width = width;
            ExpandedView.Opacity = value ? 1 : 0;
            return;
        }
        Animate(this, HeightProperty, windowHeight);
        Animate(Capsule, FrameworkElement.HeightProperty, height);
        Animate(Capsule, FrameworkElement.WidthProperty, width);
        ExpandedView.BeginAnimation(OpacityProperty, new DoubleAnimation(value ? 0 : 1, value ? 1 : 0, TimeSpan.FromMilliseconds(280)));
    }

    private static void Animate(FrameworkElement element, DependencyProperty property, double target)
    {
        double current = property == FrameworkElement.HeightProperty ? element.ActualHeight : element.ActualWidth;
        element.BeginAnimation(property, new DoubleAnimation(current, target, TimeSpan.FromMilliseconds(320))
        { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut } });
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true)
        {
            Topmost = _settings.AlwaysOnTop;
            Capsule.LayoutTransform = new ScaleTransform(_settings.IslandScale, _settings.IslandScale);
            SaveSettings(); UpdateClock();
            BuildNavigation();
        }
    }

    private void Window_Deactivated(object sender, EventArgs e)
    {
        // Deliberately keep the island open: it must not steal focus from the active app.
    }

    protected override void OnClosed(EventArgs e)
    {
        _clockTimer.Stop();
        base.OnClosed(e);
    }
}
