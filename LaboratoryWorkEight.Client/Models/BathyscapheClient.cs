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
    private Task _readTask;
    private Action<int, double[]> _exeQuery;

    public BathyscapheClient()
    {
        _point = new IPEndPoint(IPAddress.Any, 0);
        _socketClient = new Socket(_point.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        _socketClient.Bind(_point);
        _socketClient.SendTimeout = 10000;

        _readTask = new Task(() =>
        {
            List<byte> lostQuery = new List<byte>();
            while (true)
            {
                byte[] buffer = null;
                int readed = 0;
                if (lostQuery.Count == 0)
                {
                    buffer = new byte[1024];
                    try
                    {
                        readed = _socketClient.Receive(buffer);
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
                        readed = _socketClient.Receive(buffer, offSet, buffer.Length - offSet, SocketFlags.None);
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
                        ExeQuery(buffer[lastQueryEnsPosition..i]);
                        lastQueryEnsPosition = i + 1;
                    }
                }

                if (lastQueryEnsPosition != readed)
                {
                    lostQuery.AddRange(buffer[lastQueryEnsPosition..readed]);
                }
            }
        });
    }

    private void ExeQuery(byte[] bytes)
    {
        List<double> argiments = new List<String>(Encoding.UTF8.GetString(bytes).Split(Split)).ConvertAll(double.Parse);
        _exeQuery.Invoke((int)argiments[0], argiments[1..].ToArray());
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

    public void SetExeQuery(Action<int, double[]> exeQuery)
    {
        _exeQuery = exeQuery;
        _readTask.Start();
    }
}