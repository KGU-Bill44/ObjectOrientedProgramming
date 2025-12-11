using System;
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
                            readed = someClient.Receive(buffer);
                        }
                        else
                        {
                            int offSet = lostQuery.Count;
                            buffer = new byte[1024];
                            Array.Copy(lostQuery.ToArray(), buffer, offSet);
                            readed = someClient.Receive(buffer, offSet, buffer.Length - offSet, SocketFlags.None);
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
        _exeQueryCallback.Invoke(someClient, (int)argiments[0], argiments[1..].ToArray());
    }

    public int Port => _listenerEndPoint.Port;
}