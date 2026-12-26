
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace NightIsland;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new();
    private bool _isExpanded;
    private AppSettings _settings;

    private const double CompactHeight = 54;
    private const double ExpandedHeight = 150;
    private const double CompactWidth = 300;
    private const double ExpandedWidth = 360;

    private readonly TimeSpan AnimationDuration =
        TimeSpan.FromMilliseconds(350);

    public MainWindow()
    {
        InitializeComponent();

        _settings = SettingsStore.Load();
        Topmost = _settings.AlwaysOnTop;

        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) => UpdateClock();
        _timer.Start();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Top = 8;

        UpdateClock();
    }

    private void UpdateClock()
    {
        Clock.Text = DateTime.Now.ToString("HH:mm");
        DateText.Text = DateTime.Now.ToString("dddd, dd MMMM");

        Clock.Visibility = _settings.ShowClock
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void Animate(
        FrameworkElement element,
        DependencyProperty property,
        double target)
    {
        if (!_settings.Animations)
        {
            element.BeginAnimation(property, null);

            if (property == HeightProperty)
                element.Height = target;
            else
                element.Width = target;

            return;
        }

        double current = property == HeightProperty
            ? element.ActualHeight
            : element.ActualWidth;

        var animation = new DoubleAnimation(
            current,
            target,
            AnimationDuration)
        {
            EasingFunction = new QuadraticEase
            {
                EasingMode = EasingMode.EaseInOut
            }
        };

        element.BeginAnimation(property, animation);
    }

    private void Capsule_Click(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.OriginalSource is System.Windows.Controls.Button)
            return;

        _isExpanded = !_isExpanded;

        if (_isExpanded)
        {
            ExpandedView.Visibility = Visibility.Visible;
            CompactView.Visibility = Visibility.Visible;

            Animate(this, HeightProperty, 160);
            Animate(Capsule, HeightProperty, ExpandedHeight);
            Animate(Capsule, WidthProperty, ExpandedWidth);

            CompactView.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(1, 0, AnimationDuration));

            ExpandedView.BeginAnimation(
                OpacityProperty,
                new DoubleAnimation(0, 1, AnimationDuration));
        }
        else
        {
            Animate(this, HeightProperty, 64);
            Animate(Capsule, HeightProperty, CompactHeight);
            Animate(Capsule, WidthProperty, CompactWidth);

            var fadeOut = new DoubleAnimation(
                1, 0, AnimationDuration);

            fadeOut.Completed += (_, _) =>
            {
                ExpandedView.Visibility = Visibility.Collapsed;
                CompactView.Visibility = Visibility.Visible;

                CompactView.BeginAnimation(
                    OpacityProperty,
                    new DoubleAnimation(0, 1, AnimationDuration));
            };

            ExpandedView.BeginAnimation(OpacityProperty, fadeOut);
        }
    }

    private void Settings_Click(
        object sender,
        RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow(_settings)
        {
            Owner = this
        };

        settingsWindow.ShowDialog();

        _settings = SettingsStore.Load();
        Topmost = _settings.AlwaysOnTop;
        UpdateClock();
    }
}
