
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace NightIsland;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new();
    private bool _isExpanded = false;

    public MainWindow()
    {
        InitializeComponent();

        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) => UpdateClock();
        _timer.Start();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        PositionIsland();
        UpdateClock();
    }

    private void PositionIsland()
    {
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Top = 8;
    }

    private void UpdateClock()
    {
        Clock.Text = DateTime.Now.ToString("HH:mm");
        DateText.Text = DateTime.Now.ToString("dddd, dd MMMM");
    }

    private void Capsule_Click(object sender, MouseButtonEventArgs e)
    {
        _isExpanded = !_isExpanded;

        double targetHeight = _isExpanded ? 150 : 54;
        double targetWidth = _isExpanded ? 360 : 300;

        var duration = TimeSpan.FromMilliseconds(300);

        var heightAnimation = new DoubleAnimation(
            Height, targetHeight, duration)
        {
            EasingFunction = new QuadraticEase
            {
                EasingMode = EasingMode.EaseInOut
            }
        };

        var widthAnimation = new DoubleAnimation(
            Capsule.Width, targetWidth, duration)
        {
            EasingFunction = new QuadraticEase
            {
                EasingMode = EasingMode.EaseInOut
            }
        };

        BeginAnimation(HeightProperty, heightAnimation);
        Capsule.BeginAnimation(WidthProperty, widthAnimation);

        if (_isExpanded)
        {
            CompactView.Visibility = Visibility.Collapsed;
            ExpandedView.Visibility = Visibility.Visible;

            var fadeIn = new DoubleAnimation(0, 1, duration);
            ExpandedView.BeginAnimation(OpacityProperty, fadeIn);
        }
        else
        {
            var fadeOut = new DoubleAnimation(1, 0, duration);
            fadeOut.Completed += (_, _) =>
            {
                ExpandedView.Visibility = Visibility.Collapsed;
                CompactView.Visibility = Visibility.Visible;
            };

            ExpandedView.BeginAnimation(OpacityProperty, fadeOut);
        }
    }
}
