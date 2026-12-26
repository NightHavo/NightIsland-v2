
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class MediaModule : IIslandModule
{
    private readonly MediaSessionService _media = new();

    public ModuleInfo Info =>
        new("music", "Музыка", "Управление воспроизведением", "♫");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        bool light = settings.Theme == "Standard";

        Brush mainText = light
            ? new SolidColorBrush(Color.FromRgb(30, 30, 40))
            : Brushes.White;

        Brush mutedText = new SolidColorBrush(palette.TextMuted);
        Brush accent = new SolidColorBrush(palette.Accent);
        Brush surface = new SolidColorBrush(palette.SurfaceRaised);
        Brush borderBrush = new SolidColorBrush(palette.Border);

        var panel = ModuleUi.Panel();

        panel.Children.Add(ModuleUi.Heading("Музыка"));

        panel.Children.Add(ModuleUi.Subtitle(
            "Управляй воспроизведением из приложений, интегрированных с Windows."));

        // Карточка композиции
        var card = new Border
        {
            Background = new LinearGradientBrush(
                palette.SurfaceRaised,
                palette.Surface,
                35),
            BorderBrush = borderBrush,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(17),
            Padding = new Thickness(15),
            Margin = new Thickness(0, 4, 0, 12)
        };

        var layout = new Grid();

        layout.ColumnDefinitions.Add(
            new ColumnDefinition { Width = new GridLength(94) });

        layout.ColumnDefinitions.Add(
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var coverPlaceholder = new TextBlock
        {
            Text = "♫",
            FontSize = 34,
            Foreground = accent,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        var cover = new Border
        {
            Width = 82,
            Height = 82,
            CornerRadius = new CornerRadius(12),
            Background = surface,
            BorderBrush = borderBrush,
            BorderThickness = new Thickness(1),
            Child = coverPlaceholder
        };

        Grid.SetColumn(cover, 0);
        layout.Children.Add(cover);

        var details = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center
        };

        var status = new TextBlock
        {
            Text = "ПОДКЛЮЧЕНИЕ К WINDOWS",
            FontSize = 8,
            FontWeight = FontWeights.Bold,
            Foreground = accent,
            Margin = new Thickness(0, 0, 0, 7)
        };

        var title = new TextBlock
        {
            Text = "Загрузка плеера…",
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            Foreground = mainText,
            TextTrimming = TextTrimming.CharacterEllipsis
        };

        var artist = new TextBlock
        {
            FontSize = 11,
            Foreground = mutedText,
            Margin = new Thickness(0, 4, 0, 0),
            TextTrimming = TextTrimming.CharacterEllipsis
        };

        var album = new TextBlock
        {
            FontSize = 9,
            Foreground = mutedText,
            Margin = new Thickness(0, 3, 0, 0),
            TextTrimming = TextTrimming.CharacterEllipsis
        };

        details.Children.Add(status);
        details.Children.Add(title);
        details.Children.Add(artist);
        details.Children.Add(album);

        Grid.SetColumn(details, 1);
        layout.Children.Add(details);

        card.Child = layout;
        panel.Children.Add(card);

        // Прогресс воспроизведения
        var timeline = new ProgressBar
        {
            Minimum = 0,
            Maximum = 1,
            Value = 0,
            Height = 3,
            Background = surface,
            Foreground = accent,
            BorderThickness = new Thickness(0),
            Margin = new Thickness(2, 0, 2, 5)
        };

        panel.Children.Add(timeline);

        var timeLabels = new Grid
        {
            Margin = new Thickness(1, 0, 1, 12)
        };

        var elapsed = new TextBlock
        {
            Text = "0:00",
            FontSize = 9,
            Foreground = mutedText
        };

        var remaining = new TextBlock
        {
            Text = "0:00",
            FontSize = 9,
            Foreground = mutedText,
            HorizontalAlignment = HorizontalAlignment.Right
        };

        timeLabels.Children.Add(elapsed);
        timeLabels.Children.Add(remaining);

        panel.Children.Add(timeLabels);

        // Кнопки управления
        var controls = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        Button MakeButton(
            string text,
            string hint,
            RoutedEventHandler click,
            bool primary = false)
        {
            var button = new Button
            {
                Content = text,
                ToolTip = hint,
                FontSize = primary ? 17 : 14,
                Width = primary ? 48 : 40,
                Height = primary ? 42 : 38,
                Padding = new Thickness(0),
                Margin = new Thickness(5, 0, 5, 0),
                Background = primary ? accent : surface,
                Foreground = primary && !light ? Brushes.Black : mainText,
                BorderBrush = primary ? accent : borderBrush,
                BorderThickness = new Thickness(1)
            };

            button.Click += click;

            return button;
        }

        var previous = MakeButton(
            "|◀",
            "Предыдущий трек",
            async (_, _) => await RunCommand(_media.PreviousAsync));

        var play = MakeButton(
            "▶",
            "Воспроизвести или поставить на паузу",
            async (_, _) => await RunCommand(_media.TogglePlaybackAsync),
            true);

        var next = MakeButton(
            "▶|",
            "Следующий трек",
            async (_, _) => await RunCommand(_media.NextAsync));

        controls.Children.Add(previous);
        controls.Children.Add(play);
        controls.Children.Add(next);

        panel.Children.Add(controls);

        panel.Children.Add(ModuleUi.Subtitle(
            "Поддержка зависит от приложения-плеера. Попробуй Spotify, браузер или другое приложение с поддержкой Windows Media Session."));

        // Обновление информации о композиции
        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };

        bool refreshing = false;

        async Task RefreshAsync()
        {
            if (refreshing)
                return;

            refreshing = true;

            try
            {
                var snapshot = await _media.ReadAsync();

                title.Text = snapshot.Title;
                artist.Text = snapshot.Artist;
                album.Text = snapshot.Album;
                status.Text = snapshot.Status;

                play.Content = snapshot.IsPlaying ? "Ⅱ" : "▶";

                bool available = snapshot.HasSession;

                previous.IsEnabled = available;
                play.IsEnabled = available;
                next.IsEnabled = available;

                if (snapshot.Artwork is { Length: > 0 })
                {
                    var bitmap = new BitmapImage();

                    using var stream = new MemoryStream(snapshot.Artwork);

                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    cover.Child = new Image
                    {
                        Source = bitmap,
                        Stretch = Stretch.UniformToFill
                    };
                }
                else
                {
                    cover.Child = coverPlaceholder;
                }

                if (snapshot.Duration > TimeSpan.Zero)
                {
                    double progress =
                        snapshot.Position.TotalSeconds /
                        snapshot.Duration.TotalSeconds;

                    timeline.Value = Math.Clamp(progress, 0, 1);

                    elapsed.Text = FormatTime(snapshot.Position);
                    remaining.Text = FormatTime(snapshot.Duration);
                }
                else
                {
                    timeline.Value = 0;
                    elapsed.Text = "0:00";
                    remaining.Text = "0:00";
                }
            }
            catch
            {
                status.Text = "МЕДИА-СЕАНС НЕДОСТУПЕН";
                title.Text = "Не удалось получить данные";
                artist.Text = "Проверь поддержку плеера Windows";

                previous.IsEnabled = false;
                play.IsEnabled = false;
                next.IsEnabled = false;
            }
            finally
            {
                refreshing = false;
            }
        }

        timer.Tick += async (_, _) => await RefreshAsync();

        timer.Start();

        panel.Unloaded += (_, _) => timer.Stop();

        _ = RefreshAsync();

        return panel;
    }

    private static async Task RunCommand(Func<Task> command)
    {
        try
        {
            await command();
        }
        catch
        {
        }
    }

    private static string FormatTime(TimeSpan time) =>
        $"{(int)time.TotalMinutes}:{time.Seconds:00}";
}
