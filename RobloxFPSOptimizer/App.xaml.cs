using System.Configuration;
using System.Data;
using System.Windows;

namespace RobloxFPSOptimizer;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // Set dark theme if possible, but for now, keep default
    }
}

