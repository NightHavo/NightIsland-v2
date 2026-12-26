using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class MediaModule : IIslandModule
{
    private readonly MediaSessionService _media = new();
    public ModuleInfo Info => new("music", "Музыка", "Плеер и управление", "♫");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        var accent = new SolidColorBrush(palette.Accent);
        var muted = new SolidColorBrush(palette.TextMuted);
        var text = settings.Theme == "Standard" ? new SolidColorBrush(Color.FromRgb(30, 30, 40)) : Brushes.White;
        var surface = new SolidColorBrush(palette.SurfaceRaised);
        var borderBrush = new SolidColorBrush(palette.Border);

        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Музыка"));
        panel.Children.Add(ModuleUi.Subtitle("Управление активным медиа-сеансом Windows."));

        var hero = new Border
        {
            Background = new LinearGradientBrush(palette.SurfaceRaised, palette.Surface, 35),
            BorderBrush = borderBrush, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18), Padding = new Thickness(16),
            Margin = new Thickness(0, 3, 0, 13)
        };
        var layout = new Grid();
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(104) });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var cover = new Border
        {
            Width = 88, Height = 88, CornerRadius = new CornerRadius(13),
            Background = new LinearGradientBrush(palette.AccentSoft, palette.Surface, 45),
            ClipToBounds = true,
            Child = new TextBlock { Text = "♫", FontSize = 35, Foreground = accent,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        Grid.SetColumn(cover, 0); layout.Children.Add(cover);

        var details = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var status = new TextBlock { Text = "ПОДКЛЮЧЕНИЕ", FontSize = 8, FontWeight = FontWeights.Bold, Foreground = accent, Margin = new Thickness(0, 0, 0, 7) };
        var title = new TextBlock { Text = "Загрузка плеера…", FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = text, TextTrimming = TextTrimming.CharacterEllipsis };
        var artist = new TextBlock { FontSize = 11, Foreground = muted, Margin = new Thickness(0, 4, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        var album = new TextBlock { FontSize = 9, Foreground = muted, Opacity = 0.75, Margin = new Thickness(0, 3, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        details.Children.Add(status); details.Children.Add(title); details.Children.Add(artist); details.Children.Add(album);
        Grid.SetColumn(details, 1); layout.Children.Add(details); hero.Child = layout;
        panel.Children.Add(hero);

        var seek = new Slider
        {
            Minimum = 0, Maximum = 1, Value = 0, Height = 22,
            IsMoveToPointEnabled = true, Focusable = false,
            Margin = new Thickness(0, 0, 0, 0),
            Foreground = accent, Background = new SolidColorBrush(palette.Border),
            ToolTip = "Перемотка трека"
        };
        panel.Children.Add(seek);
        var timeGrid = new Grid { Margin = new Thickness(2, -2, 2, 12) };
        var elapsed = new TextBlock { Text = "0:00", FontSize = 9, Foreground = muted };
        var durationLabel = new TextBlock { Text = "0:00", FontSize = 9, Foreground = muted, HorizontalAlignment = HorizontalAlignment.Right };
        timeGrid.Children.Add(elapsed); timeGrid.Children.Add(durationLabel); panel.Children.Add(timeGrid);

        var controls = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        Button MakeButton(string glyph, string hint, RoutedEventHandler click, bool primary = false)
        {
            var button = new Button
            {
                Content = glyph, ToolTip = hint, FontSize = primary ? 17 : 14,
                Width = primary ? 48 : 40, Height = primary ? 42 : 38,
                Padding = new Thickness(0), Margin = new Thickness(5, 0, 5, 0),
                Background = primary ? new SolidColorBrush(palette.AccentSoft) : surface,
                BorderBrush = borderBrush, Foreground = text
            };
            button.Click += click;
            return button;
        }
        var previous = MakeButton("|◀", "Предыдущий трек", async (_, _) => await RunCommand(_media.PreviousAsync));
        var play = MakeButton("▶", "Воспроизвести или поставить на паузу", async (_, _) => await RunCommand(_media.TogglePlaybackAsync), true);
        var next = MakeButton("▶|", "Следующий трек", async (_, _) => await RunCommand(_media.NextAsync));
        controls.Children.Add(previous); controls.Children.Add(play); controls.Children.Add(next); panel.Children.Add(controls);

        panel.Children.Add(new Border
        {
            Background = surface, BorderBrush = borderBrush, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(12), Margin = new Thickness(0, 15, 0, 0),
            Child = new TextBlock { Text = "Перемотка доступна, если сам плеер Windows разрешает изменение позиции. Поддержка обложек и кнопок зависит от приложения.",
                FontSize = 10, Foreground = muted, TextWrapping = TextWrapping.Wrap, LineHeight = 15 }
        });

        var pollTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        var renderTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        MediaSnapshot? current = null;
        bool polling = false;
        bool dragging = false;
        bool seekPending = false;
        string artworkKey = string.Empty;

        seek.PreviewMouseLeftButtonDown += (_, _) => dragging = true;
        seek.PreviewMouseLeftButtonUp += async (_, _) =>
        {
            dragging = false;
            if (current is { HasSession: true, CanSeek: true, Duration: var d } && d > TimeSpan.Zero)
            {
                seekPending = true;
                try { await _media.SeekAsync(TimeSpan.FromSeconds(d.TotalSeconds * seek.Value)); }
                catch { }
                finally { seekPending = false; }
                _ = RefreshAsync();
            }
        };

        async Task RefreshAsync()
        {
            if (polling) return;
            polling = true;
            try
            {
                current = await _media.ReadAsync();
                status.Text = current.Status;
                title.Text = current.Title;
                artist.Text = current.Artist;
                album.Text = current.Album;
                play.Content = current.IsPlaying ? "Ⅱ" : "▶";
                previous.IsEnabled = play.IsEnabled = next.IsEnabled = current.HasSession;
                seek.IsEnabled = current.HasSession && current.CanSeek && current.Duration > TimeSpan.Zero;
                durationLabel.Text = FormatTime(current.Duration);
                string key = current.Title + "\u001f" + current.Artist + "\u001f" + current.Album;
                if (key != artworkKey)
                {
                    artworkKey = key;
                    if (current.Artwork is { Length: > 0 })
                    {
                        var bitmap = new BitmapImage();
                        using var stream = new MemoryStream(current.Artwork);
                        bitmap.BeginInit(); bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = stream; bitmap.EndInit(); bitmap.Freeze();
                        cover.Child = new Image { Source = bitmap, Stretch = Stretch.UniformToFill };
                    }
                    else
                    {
                        cover.Child = new TextBlock { Text = "♫", FontSize = 35, Foreground = accent,
                            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                    }
                }
                if (!dragging && !seekPending) UpdateTimeline();
            }
            catch
            {
                status.Text = "МЕДИА-СЕАНС НЕДОСТУПЕН";
                title.Text = "Не удалось получить данные";
                artist.Text = "Проверь поддержку плеера Windows";
                previous.IsEnabled = play.IsEnabled = next.IsEnabled = seek.IsEnabled = false;
            }
            finally { polling = false; }
        }

        void UpdateTimeline()
        {
            if (current is null || current.Duration <= TimeSpan.Zero)
            {
                seek.Value = 0; elapsed.Text = "0:00"; durationLabel.Text = "0:00"; return;
            }
            TimeSpan position = current.Position;
            if (current.IsPlaying)
            {
                var age = DateTimeOffset.UtcNow - current.TimelineUpdatedAt;
                if (age > TimeSpan.Zero && age < TimeSpan.FromMinutes(2)) position += age;
            }
            if (position > current.Duration) position = current.Duration;
            if (position < TimeSpan.Zero) position = TimeSpan.Zero;
            seek.Value = Math.Clamp(position.TotalSeconds / current.Duration.TotalSeconds, 0, 1);
            elapsed.Text = FormatTime(position);
            durationLabel.Text = FormatTime(current.Duration);
        }

        renderTimer.Tick += (_, _) => { if (!dragging && !seekPending) UpdateTimeline(); };
        pollTimer.Tick += async (_, _) => await RefreshAsync();
        pollTimer.Start(); renderTimer.Start();
        panel.Unloaded += (_, _) => { pollTimer.Stop(); renderTimer.Stop(); };
        _ = RefreshAsync();
        return panel;
    }

    private static async Task RunCommand(Func<Task> command)
    {
        try { await command(); } catch { }
    }

    private static string FormatTime(TimeSpan time) => $"{(int)time.TotalMinutes}:{time.Seconds:00}";
}
