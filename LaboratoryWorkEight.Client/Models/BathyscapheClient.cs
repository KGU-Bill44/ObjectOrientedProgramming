using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace LaboratoryWorkEight.Client.Models;

public class BathyscapheClient
{
    private IPEndPoint _point;
    private Socket _socketClient;
    private readonly byte Eof = 0x04;
    private readonly char Split = ' ';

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
        StringBuilder list = new StringBuilder();
        list.Append(code);

        if (argumants.Length > 0)
        {
            list.Append(Split);
        }
        
        list.Append(string.Join(Split, argumants));

        List<byte> bytes = new List<byte>();
        bytes.AddRange(Encoding.UTF8.GetBytes(list.ToString()));
        bytes.Add(Eof);

        _socketClient.SendAsync(bytes.ToArray());
    }

    public void Close()
    {
        SendAsync(7);
        _socketClient.Shutdown(SocketShutdown.Both);
        _socketClient.Close();
    }
}