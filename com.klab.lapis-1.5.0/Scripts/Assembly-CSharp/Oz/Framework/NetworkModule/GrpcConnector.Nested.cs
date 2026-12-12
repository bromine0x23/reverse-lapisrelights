// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GrpcConnector 嵌套类型（CntState / RequestInfo / HostInfo）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

namespace Oz.Framework.NetworkModule
{
    public partial class GrpcConnector
    {
        public enum CntState
        {
            Init = 0,
            Connecting = 1,
            Connected = 2,
            Closed = 3,
        }

        private class RequestInfo
        {
            public byte[] requestData;   // 0x10
            public byte[] rawData;       // 0x18
            public int msgId;            // 0x20
            public bool needAuth;        // 0x24
            public bool isRetry;         // 0x25
            public string msgStr;        // 0x28

            // RVA: 0x2EDB478
            public RequestInfo()
            {
            }
        }

        private class HostInfo
        {
            public string Ip;    // 0x10
            public int Port;     // 0x18

            // RVA: 0x2EDA908
            public string IpPort
            {
                get
                {
                    int idx = Ip.LastIndexOf(':');   // 0x2EDA958
                    string host = idx >= 1 ? Ip.Substring(0, idx) : Ip;   // 0x2EDA98C
                    return host + ":" + Port;                              // 0x2EDA9E0
                }
            }

            // RVA: 0x2EDA900
            public HostInfo()
            {
            }
        }
    }
}
