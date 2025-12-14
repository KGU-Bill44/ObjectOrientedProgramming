using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LaboratoryWorkEight.Server.Models;
using LaboratoryWorkEight.Server.ViewModels;
using MainWindow = LaboratoryWorkEight.Server.Views.MainWindow;

namespace LaboratoryWorkEight.Server;

public partial class App : Application
{
    private BathyscapheServer _server;

    public App()
    {
        _server = new BathyscapheServer();
    }

    public static App Current => (App)Application.Current;

    public BathyscapheServer Server => _server;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Exit += OnExit;
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnExit(object sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        _server.Stop();
    }
}