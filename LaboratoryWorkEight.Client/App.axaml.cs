using System;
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
    private ConnectToWindow _connect;
    private MainWindow _mainWindow;

    public BathyscapheClient MainSocket => _mainSocket;

    public static App Current => (App)Application.Current;

    public override void Initialize()
    {
        _mainSocket = new BathyscapheClient();
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            ConnectToModel connect = new ConnectToModel();
            desktop.Exit += OnAppExit;
            connect.Connected += Connect;
            desktop.MainWindow = new ConnectToWindow()
            {
                DataContext = connect
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnAppExit(object sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        MainSocket?.Close();
    }

    private void Connect(object sender, EventArgs e)
    {
        if (sender is ConnectToModel model)
        {
            model.Connected -= Connect;
        }
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Window connectWindow = desktop.MainWindow;
            desktop.MainWindow = new MainWindow()
            {
                DataContext = new MainWindowViewModel(),
            };
            desktop.MainWindow.Show();
            connectWindow?.Close();
        }
    }

    public void ToConnect()
    {
        _mainSocket.Showdown();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Window mainWindow = desktop.MainWindow;
            ConnectToModel connect = new ConnectToModel();
            connect.Connected += Connect;
            desktop.MainWindow = new ConnectToWindow()
            {
                DataContext = connect
            };
            desktop.MainWindow.Show();
            mainWindow?.Close();
        }
    }
}