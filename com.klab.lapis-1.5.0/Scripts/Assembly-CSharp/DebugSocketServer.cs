// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DebugSocketServer
//  来源：dump_model.json + IDA ARM64
//        .ctor 0x12D3048 / Destroy 0x12D32DC / .cctor 0x12D3E58
//        ListenClientConnect 0x12D3410 / recv 0x12D387C
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class DebugSocketServer
{
    private const int HEADER_NUM = 8;

    private byte[] result;                                            // 0x10
    private string ipStr;                                             // 0x18
    private int myProt;                                               // 0x20
    private Socket serverSocket;                                      // 0x28
    private Thread connectThread;                                     // 0x30
    private List<Thread> threadPools;                                 // 0x38
    private static Dictionary<string, Socket> clientConnectionItems;  // 0x0

    // RVA: 0x12D3048
    public DebugSocketServer()
    {
        result = new byte[1024];
        ipStr = "0.0.0.0";
        myProt = 10055;
        threadPools = new List<Thread>();

        IPAddress address = IPAddress.Parse(ipStr);
        serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        IPEndPoint localEP = new IPEndPoint(address, myProt);
        serverSocket.Bind(localEP);
        serverSocket.Listen(10);

        object[] args = new object[1];
        args[0] = serverSocket.LocalEndPoint.ToString();
        Debug.LogFormat("启动监听{0}成功", args);

        connectThread = new Thread(ListenClientConnect);
        connectThread.IsBackground = true;
        connectThread.Start();
    }

    // RVA: 0x12D32DC
    public void Destroy()
    {
        serverSocket.Close();
        connectThread.Abort();
        connectThread = null;

        foreach (Thread thread in threadPools)
        {
            thread.Abort();
        }
        threadPools.Clear();
    }

    // RVA: 0x12D3410
    private void ListenClientConnect()
    {
        try
        {
            while (true)
            {
                Socket client = serverSocket.Accept();
                string message = string.Concat(new object[]
                {
                    "连接服务端成功！",
                    ((IPEndPoint)client.RemoteEndPoint).Address,
                    "，本地端口",
                    ((IPEndPoint)client.RemoteEndPoint).Port.ToString()
                });

                client.Send(Encoding.UTF8.GetBytes(message));
                LuaDebugSupport.PrcoessServerLog(message);

                clientConnectionItems.Add(client.RemoteEndPoint.ToString(), client);

                Thread thread = new Thread(new ParameterizedThreadStart(recv));
                thread.IsBackground = true;
                thread.Start(client);
                threadPools.Add(thread);
            }
        }
        catch (Exception e)
        {
            LuaDebugSupport.PrcoessServerLog(e.ToString());
        }
    }

    // RVA: 0x12D387C
    private void recv(object socketclientpara)
    {
        Socket socket = socketclientpara as Socket;
        MemoryStream stream = new MemoryStream();
        byte[] buffer = new byte[1024];

        int total = 0;
        int bodyLength = 0;
        int fileLength = 0;
        bool headerParsed = false;

        while (true)
        {
            buffer = new byte[1024];
            int received = socket.Receive(buffer);

            stream.Position = total;
            stream.Write(buffer, 0, buffer.Length);
            total += received;

            if (total >= 9 || headerParsed)
            {
                if (!headerParsed)
                {
                    stream.Position = 0;

                    byte[] bodyLengthBytes = new byte[4];
                    stream.Read(bodyLengthBytes, 0, 4);
                    bodyLength = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(bodyLengthBytes, 0));

                    byte[] fileLengthBytes = new byte[4];
                    stream.Read(fileLengthBytes, 0, 4);
                    fileLength = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(fileLengthBytes, 0));
                }

                int need = bodyLength + fileLength + HEADER_NUM;
                if (total < need)
                {
                    headerParsed = true;
                }
                else
                {
                    byte[] body = new byte[bodyLength];
                    byte[] file = new byte[fileLength];

                    stream.Position = HEADER_NUM;
                    stream.Read(body, 0, bodyLength);
                    stream.Read(file, 0, fileLength);

                    if (need == total)
                    {
                        stream = new MemoryStream();
                        total = 0;
                    }
                    else
                    {
                        int position = (int)stream.Position;
                        total -= position;

                        byte[] rest = new byte[total];
                        stream.Position = need;
                        stream.Read(rest, 0, total);
                        stream = new MemoryStream(rest);
                    }

                    string content = new UTF8Encoding().GetString(body, 0, body.Length);
                    LuaDebugSupport.PrcoessServerMsg(content, file);

                    fileLength = 0;
                    bodyLength = 0;
                    headerParsed = false;
                }
            }
        }
    }

    // RVA: 0x12D3E58
    static DebugSocketServer()
    {
        clientConnectionItems = new Dictionary<string, Socket>();
    }
}
