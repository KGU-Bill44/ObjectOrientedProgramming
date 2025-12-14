using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LaboratoryWorkEight.Client.Models;

public class BathyscapheClient
{
    private Socket _socket;
    private const byte Eof = 0x04;
    private const char Split = ' ';
    private bool _isConnect;
    private CancellationTokenSource  _sourceToken;

    private Action<int, double[]> _onCommand;

    public void Connect(string host, int port, Action<bool> collBack)
    {
        try
        {
            _sourceToken = new CancellationTokenSource();
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _socket.Connect(host, port);
            _isConnect = true;
            Task.Run(ReadLoop);
        }
        catch
        {
        }

        collBack.Invoke(_socket.Connected);
    }

    private void ReadLoop()
    {
        var buffer = new List<byte>();
        var temp = new byte[1024];

        try
        {
            while (!_sourceToken.IsCancellationRequested)
            {
                int read = _socket.Receive(temp);
                if (read <= 0) break;

                for (int i = 0; i < read; i++)
                {
                    if (temp[i] == Eof)
                    {
                        ProcessMessage(buffer.ToArray());
                        buffer.Clear();
                    }
                    else buffer.Add(temp[i]);
                }
            }
        }
        catch
        {
        }
    }

    private void ProcessMessage(byte[] data)
    {
        var parts = Encoding.UTF8.GetString(data).Split(Split);
        int code = int.Parse(parts[0]);
        double[] args = parts.Skip(1).Select(double.Parse).ToArray();

        _onCommand?.Invoke(code, args);
    }

    public void Send(int code, params object[] args)
    {
        var msg = $"{code}";
        if (args.Length > 0)
            msg += Split + string.Join(Split, args);

        var bytes = Encoding.UTF8.GetBytes(msg);
        var packet = bytes.Concat(new[] { Eof }).ToArray();

        if (_isConnect)
        {
            _socket.Send(packet);
        }
    }

    public void Close()
    {
        Send(7);
        Showdown();
    }

    public void SetExeQuery(Action<int, double[]> callback)
        => _onCommand = callback;

    public void Showdown()
    {
        _isConnect = false;
        _sourceToken.Cancel();
        _socket.Shutdown(SocketShutdown.Both);
        _socket.Close();
    }
}