using System.Windows;
using KotoFlow.App.Services;

namespace KotoFlow.App;

public partial class App : Application
{
    private ImeController? _controller;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _controller = new ImeController();
        _controller.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _controller?.Dispose();
        base.OnExit(e);
    }
}
