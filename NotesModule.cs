using System.Windows;
using System.Windows.Controls;
using NightIsland.Core;

namespace NightIsland.Modules;

public sealed class NotesModule : IIslandModule
{
    public ModuleInfo Info => new("notes", "Заметки", "Локальный блокнот", "▤");
    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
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
            FontSize = 14,
            Foreground = System.Windows.Media.Brushes.White,
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(25,25,30)),
            BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(54,54,64)),
            CaretBrush = System.Windows.Media.Brushes.White
        };
        editor.TextChanged += (_, _) => { settings.NoteText = editor.Text; settingsChanged(); };
        panel.Children.Add(editor);
        return panel;
    }
}
