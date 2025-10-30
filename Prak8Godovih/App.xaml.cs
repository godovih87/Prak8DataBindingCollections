using System.Configuration;
using System.Data;
using System.Windows;

namespace Prak8Godovih;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ThemeHelper.ApplySaved();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);
    }
}