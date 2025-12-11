using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace LaboratoryWorkEight.Client.Models;

public class BathyscapheClient
{
    private IPEndPoint _point;
    private Socket _socketClient;
    private readonly byte Eof = 0x04;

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
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            collBack.Invoke(_socketClient.Connected);
        });
    }

    public void SendAsync(int code, params object[] argumants)
    {
        List<byte> list = new List<byte>();
        byte bCode = Convert.ToByte(code);
        list.Add(bCode);
        foreach (var o in argumants)
        {
            list.Add(Convert.ToByte(o));
        }

        list.Add(Eof);

        _socketClient.SendAsync(list.ToArray());
    }

    public void Close()
    {
        SendAsync(7);
        _socketClient.Shutdown(SocketShutdown.Both);
        _socketClient.Close();
    }
}