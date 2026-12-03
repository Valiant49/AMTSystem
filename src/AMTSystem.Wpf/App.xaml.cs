using System.Configuration;
using System.Data;
using System.Windows;

namespace AMTSystem.Wpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        AMTSystem.Wpf.TrackingModule.Instance.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        AMTSystem.Wpf.TrackingModule.Instance.StopAsync().GetAwaiter().GetResult();
        base.OnExit(e);
    }
}

