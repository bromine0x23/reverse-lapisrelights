// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TcpServer.ProtoFilter / SimpleProtocolFilter / TcpClientState
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  协议：4 字节小端长度头 + Encoding.Default 文本正文
// =============================================================================

using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace TcpServer
{
    public interface ProtoFilter
    {
        void input(byte[] data);
        List<string> swap_msgs();
    }

    public class SimpleProtocolFilter : ProtoFilter
    {
        private byte[] buf;        // 0x10
        private int HEADER_SIZE;   // 0x18
        private List<string> msgs; // 0x20

        // RVA: 0x1445F88
        public SimpleProtocolFilter()
        {
            buf = new byte[0];
            HEADER_SIZE = 4;
            msgs = new List<string>();
        }

        // RVA: 0x1447E5C
        public void input(byte[] data)
        {
            buf = Combine(buf, data);
            while (HEADER_SIZE < buf.Length)
            {
                int length = BitConverter.ToInt32(buf, 0);
                if (length + HEADER_SIZE > buf.Length) break;
                string message = Encoding.Default.GetString(
                    Slice(buf, HEADER_SIZE, HEADER_SIZE + length));
                msgs.Add(message);
                buf = Slice(buf, HEADER_SIZE + length, buf.Length);
            }
        }

        // RVA: 0x14480D8
        public List<string> swap_msgs()
        {
            List<string> result = msgs;
            msgs = new List<string>();
            return result;
        }

        // RVA: 0x1448150
        public byte[] pack(string content)
        {
            // 0x1448194 读取 String.Length，先写字符数再编码，不是编码后的字节数。
            byte[] header = BitConverter.GetBytes(content.Length);
            if (!BitConverter.IsLittleEndian) Array.Reverse(header);
            return Combine(header, Encoding.Default.GetBytes(content));
        }

        // RVA: 0x1447F98
        private static byte[] Combine(byte[] first, byte[] second)
        {
            byte[] result = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, result, 0, first.Length);
            Buffer.BlockCopy(second, 0, result, first.Length, second.Length);
            return result;
        }

        // RVA: 0x144804C
        public byte[] Slice(byte[] source, int start, int end)
        {
            int length = end - start;
            byte[] result = new byte[length];
            Array.Copy(source, start, result, 0, length);
            return result;
        }
    }

    public class TcpClientState
    {
        // RVA: 0x1448238 / 0x1448240
        public TcpClient TcpClient { get; private set; }   // 0x10
        // RVA: 0x1448248 / 0x1448250
        public byte[] Buffer { get; private set; }         // 0x18
        // RVA: 0x1448258 / 0x1448260
        public ProtoFilter Prot { get; private set; }      // 0x20

        // RVA: 0x1446018
        public TcpClientState(TcpClient tcpClient, byte[] buffer, ProtoFilter prot)
        {
            if (tcpClient == null) throw new ArgumentNullException(nameof(tcpClient));
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            if (prot == null) throw new ArgumentNullException(nameof(prot));
            TcpClient = tcpClient;
            Buffer = buffer;
            Prot = prot;
        }

        // RVA: 0x14461A0
        public NetworkStream NetworkStream => TcpClient.GetStream();
    }
}
