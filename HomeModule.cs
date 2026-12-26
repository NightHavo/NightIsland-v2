using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NightIsland.Core;

namespace NightIsland.Modules;

public sealed class HomeModule : IIslandModule
{
    public ModuleInfo Info => new("home", "Главная", "Обзор острова", "⌂");
    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Добро пожаловать"));
        panel.Children.Add(ModuleUi.Subtitle("Твой компактный центр управления Windows."));
        var hero = new Border { Background = new LinearGradientBrush(Color.FromRgb(48, 39, 67), Color.FromRgb(25, 25, 34), 25), BorderBrush = new SolidColorBrush(Color.FromRgb(82, 67, 110)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(15), Padding = new Thickness(17), Margin = new Thickness(0, 9, 0, 15) };
        var heroStack = new StackPanel();
        heroStack.Children.Add(new TextBlock { Text = "YOUR DESKTOP, IN FLOW", Foreground = new SolidColorBrush(Color.FromRgb(205, 190, 238)), FontSize = 9, FontWeight = FontWeights.Bold });
        heroStack.Children.Add(new TextBlock { Text = "Всё важное —\nв одном месте.", Foreground = Brushes.White, FontSize = 22, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 9, 0, 5) });
        heroStack.Children.Add(new TextBlock { Text = "NIGHT ISLAND постепенно становится твоим персональным пространством управления.", Foreground = new SolidColorBrush(Color.FromRgb(184, 178, 196)), FontSize = 11, TextWrapping = TextWrapping.Wrap });
        hero.Child = heroStack;
        panel.Children.Add(hero);
        var cards = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 8) };
        cards.Children.Add(ModuleUi.InfoCard("СИСТЕМА", "Мониторинг CPU и памяти", "◫"));
        cards.Children.Add(ModuleUi.InfoCard("ЗАМЕТКИ", "Локальные записи", "▤"));
        cards.Children.Add(ModuleUi.InfoCard("ВНЕШНИЙ ВИД", settings.Theme + " · тема острова", "◐"));
        cards.Children.Add(ModuleUi.InfoCard("БЫСТРЫЙ ДОСТУП", "Настройки в один клик", "☷"));
        panel.Children.Add(cards);
        panel.Children.Add(ModuleUi.Subtitle("Новые функции будут появляться отдельными модулями, не перегружая интерфейс."));
        return panel;
    }
}
