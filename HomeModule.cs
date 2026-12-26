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
        panel.Children.Add(ModuleUi.Heading("NIGHT ISLAND"));
        panel.Children.Add(ModuleUi.Subtitle("Тихий центр управления Windows"));
        var cards = new UniformGrid { Columns = 2, Margin = new Thickness(0, 18, 0, 0) };
        cards.Children.Add(ModuleUi.InfoCard("СИСТЕМА", "Мониторинг процессора и памяти", "◫"));
        cards.Children.Add(ModuleUi.InfoCard("ЗАМЕТКИ", "Локальные записи без облака", "▤"));
        cards.Children.Add(ModuleUi.InfoCard("ТАЙМЕР", "Обратный отсчёт прямо на острове", "◷"));
        cards.Children.Add(ModuleUi.InfoCard("РАСКЛАДКА", "Текущий язык ввода", "文"));
        panel.Children.Add(cards);
        panel.Children.Add(ModuleUi.Subtitle("Выбери раздел слева. Новые модули будут подключаться сюда без переделки ядра."));
        return panel;
    }
}
