using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LaboratoryWorkEight.Server.Models;

public class BathyscapheServer
{
    private readonly Action<Socket, int, double[]> _exeQueryCallback;
    private IPEndPoint _listenerEndPoint;
    private Socket _listener;
    private CancellationTokenSource _tokenCreator;
    private Task _listenThread;
    private bool _isOpened;
    private List<Task> _connectingClients;
    private ConcurrentBag<Socket> _connectingClientsSockets;
    private readonly byte Eof = 0x04;
    private readonly int CapacityQueue = 10;
    private readonly char Split = ' ';

    public BathyscapheServer(Action<Socket, int, double[]> exeQueryCallback)
    {
        _exeQueryCallback = exeQueryCallback;
        _listenerEndPoint = new IPEndPoint(IPAddress.Any, 0);
        _listener = new Socket(_listenerEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        _listener.Bind(_listenerEndPoint);
        _listenerEndPoint = (IPEndPoint)_listener.LocalEndPoint;
        _tokenCreator = new CancellationTokenSource();
        _connectingClients = new List<Task>(CapacityQueue);
        _connectingClientsSockets = new ConcurrentBag<Socket>();
        _isOpened = false;
    }

    public void Listen()
    {
        if (_isOpened)
        {
            throw new SocketException(-1, "The server was opened earlier");
        }

        _listener.Listen(CapacityQueue);
        _listenThread = Task.Run(() =>
        {
            while (!_tokenCreator.IsCancellationRequested)
            {
                Socket someClient = _listener.Accept();
                _connectingClientsSockets.Add(someClient);
                Task connectingClient = Task.Run(() =>
                {
                    List<byte> lostQuery = new List<byte>();
                    while (!_tokenCreator.IsCancellationRequested)
                    {
                        byte[] buffer = null;
                        int readed = 0;
                        if (lostQuery.Count == 0)
                        {
                            buffer = new byte[1024];
                            try
                            {
                                readed = someClient.Receive(buffer);
                            }
                            catch (Exception e)
                            {
                                break;
                            }
                        }
                        else
                        {
                            int offSet = lostQuery.Count;
                            buffer = new byte[1024];
                            Array.Copy(lostQuery.ToArray(), buffer, offSet);
                            try
                            {
                                readed = someClient.Receive(buffer, offSet, buffer.Length - offSet, SocketFlags.None);
                            }
                            catch (Exception e)
                            {
                                break;
                            }
                        }

                        int lastQueryEnsPosition = 0;
                        for (int i = lastQueryEnsPosition; i < readed; i++)
                        {
                            if (buffer[i] == Eof)
                            {
                                ExeQuery(someClient, buffer[lastQueryEnsPosition..i]);
                                lastQueryEnsPosition = i + 1;
                            }
                        }

                        if (lastQueryEnsPosition != readed)
                        {
                            lostQuery.AddRange(buffer[lastQueryEnsPosition..readed]);
                        }
                    }
                    _connectingClientsSockets.TryTake(out var someClients);
                }, _tokenCreator.Token);

                _connectingClients.Add(connectingClient);
            }
        }, _tokenCreator.Token);

        _isOpened = true;
    }

    public void Stop()
    {
        if (!_isOpened)
        {
            throw new SocketException(-1, "The server was closed earlier");
        }

        _listener.Shutdown(SocketShutdown.Both);
        _listener.Close();
        _tokenCreator.Cancel();

        _isOpened = false;
    }

    private void ExeQuery(Socket someClient, byte[] bytes)
    {
        List<double> argiments = new List<String>(Encoding.UTF8.GetString(bytes).Split(Split))
            .ConvertAll(double.Parse);
        int code = (int)argiments[0];
        _exeQueryCallback.Invoke(someClient, code, argiments[1..].ToArray());

        if (code == 7)
        {
            someClient.Shutdown(SocketShutdown.Both);
            someClient.Close();
            _connectingClients.RemoveAll(t => t.Status == TaskStatus.Faulted || t.Status == TaskStatus.Canceled);
        }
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

        foreach (var socket in _connectingClientsSockets)
        {
            socket.SendAsync(bytes.ToArray());
        }
    }

    public int Port => _listenerEndPoint.Port;
}