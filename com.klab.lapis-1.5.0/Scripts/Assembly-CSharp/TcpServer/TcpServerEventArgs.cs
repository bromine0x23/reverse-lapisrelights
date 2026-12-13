// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TcpServer 事件参数
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Net.Sockets;

namespace TcpServer
{
    public class TcpClientConnectedEventArgs : EventArgs
    {
        // RVA: 0x1448218 / 0x1448220
        public TcpClient TcpClient { get; private set; }

        // RVA: 0x1446EC4
        public TcpClientConnectedEventArgs(TcpClient tcpClient)
        {
            if (tcpClient == null) throw new ArgumentNullException(nameof(tcpClient));
            TcpClient = tcpClient;
        }
    }

    public class TcpClientDisconnectedEventArgs : EventArgs
    {
        // RVA: 0x1448228 / 0x1448230
        public TcpClient TcpClient { get; private set; }

        // RVA: 0x1446F80
        public TcpClientDisconnectedEventArgs(TcpClient tcpClient)
        {
            if (tcpClient == null) throw new ArgumentNullException(nameof(tcpClient));
            TcpClient = tcpClient;
        }
    }

    public class TcpDatagramReceivedEventArgs<T> : EventArgs
    {
        // script.json: 引用类型共享实现
        // RVA: 0x1CD6B14 / 0x1CD6B1C
        public TcpClientState Client { get; private set; }
        // RVA: 0x1CD6B24 / 0x1CD6B2C
        public TcpClient TcpClient { get; private set; }
        // RVA: 0x1CD6B34 / 0x1CD6B3C
        public T Datagram { get; private set; }

        // RVA: 0x1CD6A30
        public TcpDatagramReceivedEventArgs(TcpClientState tcpClientState, T datagram)
        {
            Client = tcpClientState;
            TcpClient = tcpClientState.TcpClient;
            Datagram = datagram;
        }
    }
}
