using System.Runtime.InteropServices;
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
        panel.Children.Add(ModuleUi.Subtitle("Основные показатели компьютера обновляются автоматически."));
        var cpu = ModuleUi.MetricCard("ПРОЦЕССОР", "—");
        var ram = ModuleUi.MetricCard("ОПЕРАТИВНАЯ ПАМЯТЬ", "—");
        var battery = ModuleUi.MetricCard("БАТАРЕЯ", "—");
        panel.Children.Add(cpu.Card);
        panel.Children.Add(ram.Card);
        panel.Children.Add(battery.Card);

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

            try
            {
                if (GetSystemPowerStatus(out var power) && power.BatteryFlag != 128 && power.BatteryLifePercent != 255)
                {
                    battery.Card.Visibility = Visibility.Visible;
                    string source = power.ACLineStatus == 1 ? " · подключена к сети" : power.ACLineStatus == 0 ? " · питание от батареи" : string.Empty;
                    battery.Value.Text = $"{power.BatteryLifePercent}%{source}";
                }
                else battery.Card.Visibility = Visibility.Collapsed;
            }
            catch { battery.Card.Visibility = Visibility.Collapsed; }
        };
        timer.Start();
        panel.Unloaded += (_, _) => timer.Stop();
        return panel;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemPowerStatus(out SystemPowerStatus systemPowerStatus);

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemPowerStatus
    {
        public byte ACLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public uint BatteryLifeTime;
        public uint BatteryFullLifeTime;
    }
}
