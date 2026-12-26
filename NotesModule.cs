
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class NotesModule : IIslandModule
{
    public ModuleInfo Info =>
        new("notes", "Заметки", "Локальный блокнот", "▤");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        bool light = settings.Theme == "Standard";

        var mainText = light
            ? new SolidColorBrush(Color.FromRgb(30, 30, 40))
            : Brushes.White;

        var editor = new TextBox
        {
            Text = settings.NoteText,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            MinHeight = 190,
            Padding = new Thickness(14),
            FontSize = 14,

            Foreground = mainText,
            Background = new SolidColorBrush(palette.SurfaceRaised),
            BorderBrush = new SolidColorBrush(palette.Border),
            CaretBrush = new SolidColorBrush(palette.Accent),

            SelectionBrush = new SolidColorBrush(palette.Accent),
            BorderThickness = new Thickness(1)
        };

        var panel = ModuleUi.Panel();

        panel.Children.Add(ModuleUi.Heading("Быстрая заметка"));

        panel.Children.Add(ModuleUi.Subtitle(
            "Текст автоматически сохраняется на этом компьютере."));

        editor.TextChanged += (_, _) =>
        {
            settings.NoteText = editor.Text;
            settingsChanged();
        };

        panel.Children.Add(editor);

        return panel;
    }
}
