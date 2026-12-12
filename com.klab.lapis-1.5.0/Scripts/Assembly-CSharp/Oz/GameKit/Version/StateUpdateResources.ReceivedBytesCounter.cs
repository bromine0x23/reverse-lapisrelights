// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  StateUpdateResources.ReceivedBytesCounter（下载统计）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

namespace Oz.GameKit.Version
{
    public partial class StateUpdateResources
    {
        private struct ReceivedBytesCounter
        {
            public float receivedTime;     // 0x0
            public ulong receivedLength;   // 0x8

            // RVA: 0x188A3F0
            public ReceivedBytesCounter(float time, ulong length)
            {
                receivedTime = time;
                receivedLength = length;
            }
        }
    }
}
