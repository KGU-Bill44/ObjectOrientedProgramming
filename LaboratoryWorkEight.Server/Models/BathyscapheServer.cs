using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LaboratoryWorkEight.Server.Models;

public class BathyscapheServer
{
    private readonly Socket _listener;
    private readonly List<Socket> _clients = new();
    private readonly CancellationTokenSource _cts = new();

    private const byte Eof = 0x04;
    private const char Split = ' ';
    private int _port;

    private Action<Socket, int, double[]> _onCommand;

    public BathyscapheServer()
    {
        _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        _listener.Bind(new IPEndPoint(IPAddress.Any, 0));
        _port = ((IPEndPoint)_listener.LocalEndPoint).Port;
        _listener.Listen(10);
    }

    public int Port => _port;

    public void SetExeQuery(Action<Socket, int, double[]> callback)
        => _onCommand = callback;

    public void Start()
    {
        Task.Run(AcceptLoop);
    }

    private async Task AcceptLoop()
    {
        while (!_cts.IsCancellationRequested)
        {
            var client = await _listener.AcceptAsync();
            lock (_clients) _clients.Add(client);
            Task.Run(() => ClientLoop(client));
        }
    }

    private void ClientLoop(Socket client)
    {
        var buffer = new List<byte>();
        var temp = new byte[1024];

        try
        {
            while (true)
            {
                int read = client.Receive(temp);
                if (read <= 0) break;

                for (int i = 0; i < read; i++)
                {
                    if (temp[i] == Eof)
                    {
                        ProcessMessage(client, buffer.ToArray());
                        buffer.Clear();
                    }
                    else buffer.Add(temp[i]);
                }
            }
        }
        catch { }
        finally
        {
            client.Close();
            lock (_clients) _clients.Remove(client);
        }
    }

    private void ProcessMessage(Socket client, byte[] data)
    {
        var parts = Encoding.UTF8.GetString(data).Split(Split);
        int code = int.Parse(parts[0]);
        double[] args = parts.Skip(1).Select(double.Parse).ToArray();

        _onCommand?.Invoke(client, code, args);

        if (code == 7)
            client.Close();
    }

    public void Send(int code, params object[] args)
    {
        var msg = $"{code}";
        if (args.Length > 0)
            msg += Split + string.Join(Split, args);

        var bytes = Encoding.UTF8.GetBytes(msg);
        var packet = bytes.Concat(new[] { Eof }).ToArray();

        _clients.AsParallel().ForAll(c =>
        {
            try
            {
                c.Send(packet);
            }
            catch (Exception e) { }
        });
    }

    public void Stop()
    {
        Send(3);
        _cts.Cancel();
        _listener.Close();
    }
}