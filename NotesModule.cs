using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class NotesModule : IIslandModule
{
    public ModuleInfo Info => new("notes", "Заметки", "Локальный блокнот", "▤");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        var main = settings.Theme == "Standard" ? new SolidColorBrush(Color.FromRgb(30, 30, 40)) : Brushes.White;
        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Быстрая заметка"));
        panel.Children.Add(ModuleUi.Subtitle("Текст автоматически сохраняется на этом компьютере."));
        var editor = new TextBox
        {
            Text = settings.NoteText,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            MinHeight = 190,
            Padding = new Thickness(14),
            FontSize = 13,
            Foreground = main,
            Background = new SolidColorBrush(palette.SurfaceRaised),
            BorderBrush = new SolidColorBrush(palette.Border),
            CaretBrush = main
        };
        editor.TextChanged += (_, _) => { settings.NoteText = editor.Text; settingsChanged(); };
        panel.Children.Add(editor);
        return panel;
    }
}
