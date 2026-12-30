// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DebugSocketClient（含嵌套 State）
//  来源：dump_model.json + IDA ARM64
//        .ctor 0x12D27A8 / Connect 0x12D2838 / OnConnect 0x12D2A24
//        SendMsg 0x12D2C7C / recv 0x12D3044（函数体仅 RET，空实现）
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class DebugSocketClient
{
    private enum State
    {
        Close = 0,
        Connecting = 1,
        Connected = 2
    }

    private Thread threadClient;                       // 0x10
    private Socket socketClient;                       // 0x18
    private State connectState;                        // 0x20
    private string ipAddr;                             // 0x28
    private int portAddr;                              // 0x30
    private MemoryStream memeryStr;                    // 0x38
    private Stack<SocketDataVO> flushList;             // 0x40

    // RVA: 0x12D27A8
    public DebugSocketClient()
    {
        memeryStr = new MemoryStream();
        flushList = new Stack<SocketDataVO>();
    }

    // RVA: 0x12D2838
    public void Connect(string ip, int port)
    {
        if (connectState == State.Connecting || connectState == State.Connected)
        {
            return;
        }

        try
        {
            ipAddr = ip;
            portAddr = port;
            connectState = State.Connecting;

            socketClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPAddress address = IPAddress.Parse(ip);
            IPEndPoint remoteEP = new IPEndPoint(address, port);
            socketClient.BeginConnect(remoteEP, new AsyncCallback(OnConnect), this);
        }
        catch (Exception)
        {
            Debug.LogError("连接失败\r\n");
            connectState = State.Close;
        }
    }

    // RVA: 0x12D2A24
    private void OnConnect(IAsyncResult ar)
    {
        socketClient.EndConnect(ar);
        threadClient = new Thread(recv);
        threadClient.IsBackground = true;
        threadClient.Start();
        connectState = State.Connected;

        while (flushList.Count > 0)
        {
            SocketDataVO data = flushList.Pop();
            SendMsg(data.json, data.fileConent);
        }
    }

    // RVA: 0x12D2C7C
    public void SendMsg(string sendMsg, byte[] fileContent = null)
    {
        if (connectState != State.Connected)
        {
            flushList.Push(new SocketDataVO(sendMsg, fileContent));
            Connect(ipAddr, portAddr);
            return;
        }

        Debug.Log("send to server :" + sendMsg);

        byte[] body = new UTF8Encoding().GetBytes(sendMsg);

        memeryStr.Position = 0;
        memeryStr.Write(BitConverter.GetBytes(IPAddress.HostToNetworkOrder(body.Length)), 0, 4);

        int fileLength = fileContent != null ? fileContent.Length : 0;
        memeryStr.Write(BitConverter.GetBytes(IPAddress.HostToNetworkOrder(fileLength)), 0, 4);

        if (fileContent != null)
        {
            memeryStr.Write(fileContent, 0, fileContent.Length);
        }

        memeryStr.Write(body, 0, body.Length);

        int length = (int)memeryStr.Position;
        byte[] buffer = new byte[length];
        memeryStr.Position = 0;
        memeryStr.Read(buffer, 0, buffer.Length);

        Debug.Log("send to server Length:" + buffer.Length);
        socketClient.Send(buffer);
    }

    // RVA: 0x12D3044
    // 二进制中该方法只有一条 RET，原始实现为空。
    private void recv()
    {
    }
}
