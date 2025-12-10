using System;
using System.Windows.Input;
using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkEight.Client.Models;

public class ConnectToModel : ReactiveObject
{
    private string ip;
    private int port;
    private BathyscapheClient _client;
    private bool _isErrorConnection;

    public event EventHandler<BathyscapheClient> onConnect = delegate { };

    public ConnectToModel()
    {
        _client = new BathyscapheClient();
        Connect = ReactiveCommand.Create(() => _client.ConnectTo(ip, port, CollBack));
    }

    private void CollBack(bool result)
    {
        Dispatcher.UIThread.Invoke(() =>
        {
            IsErrorConnection = result;
            if (result)
            {
                onConnect.Invoke(this, _client);
            }
        });
    }

    public string Ip
    {
        get => ip;
        set => this.RaiseAndSetIfChanged(ref ip, value);
    }

    public int Port
    {
        get => port;
        set => this.RaiseAndSetIfChanged(ref port, value);
    }

    public ICommand Connect { get; }

    public bool IsErrorConnection
    {
        get => _isErrorConnection;
        private set => this.RaiseAndSetIfChanged(ref _isErrorConnection, value);
    }
}