using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace LaboratoryWorkEight.Server.Models;

public class BathyscapheServer
{
    private Socket _listener;
    private CancellationTokenSource _tokenCreator;
    private Task _listenThread;
    private List<Task> _connectingClients;
    private readonly byte Eof = 0x04;

    public BathyscapheServer()
    {
        _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        _tokenCreator = new CancellationTokenSource();
        _connectingClients = new List<Task>(10);
    }

    public void Listen()
    {
        _listenThread = Task.Run(() =>
        {
            while (!_tokenCreator.IsCancellationRequested)
            {
                Socket someClient = _listener.Accept();
                Task.Run(() =>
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
                            readed = someClient.Receive(buffer, offSet,buffer.Length, SocketFlags.None);
                        }

                        int lasQueryEnsPosition = 0;
                        for (int i = lasQueryEnsPosition; i < readed; i++)
                        {
                            if (buffer[i] == Eof)
                            {
                                ExeQuery(someClient, buffer[lasQueryEnsPosition..i]);
                                lasQueryEnsPosition = lasQueryEnsPosition + 1;
                            }
                        }

                        if (lasQueryEnsPosition != readed)
                        {
                            lostQuery.AddRange(buffer[lasQueryEnsPosition..readed]);
                        }
                    }
                }, _tokenCreator.Token);
            }
        }, _tokenCreator.Token);
    }

    private void ExeQuery(Socket someClient, byte[] bytes)
    {
        Console.WriteLine(bytes);
    }
}