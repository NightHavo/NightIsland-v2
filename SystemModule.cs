using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class SystemModule : IIslandModule
{
    private readonly SystemMetricsService _metrics = new();
    public ModuleInfo Info => new("system", "Система", "Нагрузка компьютера", "◫");
    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Состояние системы"));
        panel.Children.Add(ModuleUi.Subtitle("Данные обновляются раз в секунду."));
        var cpu = ModuleUi.MetricCard("ПРОЦЕССОР", "—");
        var ram = ModuleUi.MetricCard("ОПЕРАТИВНАЯ ПАМЯТЬ", "—");
        panel.Children.Add(cpu.Card); panel.Children.Add(ram.Card);
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) =>
        {
            try
            {
                var m = _metrics.Read();
                cpu.Value.Text = $"{m.Cpu:0}%";
                ram.Value.Text = $"{m.Ram:0}%  ·  {m.UsedGb:0.0} / {m.TotalGb:0.0} ГБ";
            }
            catch { cpu.Value.Text = "Недоступно"; }
        };
        timer.Start();
        panel.Unloaded += (_, _) => timer.Stop();
        return panel;
    }
}
