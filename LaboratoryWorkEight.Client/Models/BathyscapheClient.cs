using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace LaboratoryWorkEight.Client.Models;

public class BathyscapheClient
{
    private IPEndPoint _point;
    private Socket _socketClient;

    public BathyscapheClient()
    {
        _point = new IPEndPoint(IPAddress.Any, 0);
        _socketClient = new Socket(_point.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        _socketClient.Bind(_point);
        _socketClient.SendTimeout = 10000;
    }

    public void ConnectTo(string address, int port, Action<bool> collBack)
    {
        Task.Run(() =>
        {
            try
            {
                _socketClient.Connect(address, port);
                collBack.Invoke(_socketClient.Connected);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                collBack.Invoke(_socketClient.Connected);
            }
        });
    }

    public void SendAsync(int code, params object[] argumants)
    {
        //_socketClient.SendAsync();
    }
}