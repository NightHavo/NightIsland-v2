using System.Windows;

namespace NightIsland;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        MessageBox.Show("NIGHT ISLAND V2 STARTED");
    }
}
