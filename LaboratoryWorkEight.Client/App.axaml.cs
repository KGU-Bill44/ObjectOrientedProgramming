using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LaboratoryWorkEight.Client.Models;
using LaboratoryWorkEight.Client.ViewModels;
using LaboratoryWorkEight.Client.Views;
using MainWindow = LaboratoryWorkEight.Client.Views.MainWindow;

namespace LaboratoryWorkEight.Client;

public partial class App : Application
{
    private BathyscapheClient _mainSocket;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            ConnectToModel connect = new ConnectToModel();
            connect.onConnect += Connect;
            desktop.MainWindow = new ConnectToWindow()
            {
                DataContext = connect
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void Connect(object sender, BathyscapheClient e)
    {
        _mainSocket = e;
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Window connectWindow = desktop.MainWindow;
            desktop.MainWindow = new MainWindow()
            {
                DataContext = new MainWindowViewModel(e),
            };
            connectWindow?.Close();
            desktop.MainWindow.Show();
        }
    }
}