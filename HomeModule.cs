using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class HomeModule : IIslandModule
{
    public ModuleInfo Info => new("home", "Главная", "Обзор острова", "⌂");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Твой рабочий центр"));
        panel.Children.Add(ModuleUi.Subtitle("Самое важное — в одном спокойном и аккуратном интерфейсе."));

        var hero = new Border
        {
            Background = new LinearGradientBrush(Color.FromRgb(48, 40, 65), Color.FromRgb(22, 22, 30), 25),
            BorderBrush = new SolidColorBrush(palette.Border), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16), Padding = new Thickness(18), Margin = new Thickness(0, 4, 0, 15)
        };
        var heroStack = new StackPanel();
        var eyebrow = new TextBlock { Text = "NIGHT ISLAND  /  VERSION 0.4", Foreground = new SolidColorBrush(palette.Accent), FontSize = 9, FontWeight = FontWeights.Bold };
        var headline = new TextBlock { Text = "Меньше переключений.\nБольше контроля.", Foreground = Brushes.White, FontSize = 22, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 7) };
        var description = new TextBlock { Text = "Музыка, состояние компьютера и личные инструменты — прямо на рабочем столе.", Foreground = new SolidColorBrush(Color.FromRgb(185, 180, 196)), FontSize = 11, TextWrapping = TextWrapping.Wrap, LineHeight = 17 };
        heroStack.Children.Add(eyebrow); heroStack.Children.Add(headline); heroStack.Children.Add(description);
        hero.Child = heroStack;
        panel.Children.Add(hero);

        panel.Children.Add(new TextBlock { Text = "ТВОИ МОДУЛИ", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(139, 135, 151)), Margin = new Thickness(1, 0, 0, 8) });
        var cards = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 8) };
        if (settings.ShowMusicModule) cards.Children.Add(ModuleUi.InfoCard("МУЗЫКА", "Треки, обложки и управление", "♫"));
        if (settings.ShowSystemModule) cards.Children.Add(ModuleUi.InfoCard("СИСТЕМА", "CPU, память и батарея", "◫"));
        if (settings.ShowNotesModule) cards.Children.Add(ModuleUi.InfoCard("ЗАМЕТКИ", "Твои локальные записи", "▤"));
        cards.Children.Add(ModuleUi.InfoCard("ВНЕШНИЙ ВИД", settings.Theme + " · активная тема", "◐"));
        panel.Children.Add(cards);

        var footer = new Border { Background = new SolidColorBrush(Color.FromRgb(24, 24, 31)), BorderBrush = new SolidColorBrush(Color.FromRgb(47, 46, 57)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(13), Margin = new Thickness(0, 4, 0, 0) };
        footer.Child = new TextBlock { Text = "СОВЕТ  ·  Открой настройки → Модули, чтобы скрыть ненужные разделы.", Foreground = new SolidColorBrush(Color.FromRgb(161, 156, 174)), FontSize = 10, TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(footer);
        return panel;
    }
}
