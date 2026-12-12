// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SocketDataVO（Socket 消息数据，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

public class SocketDataVO
{
    public string json;         // 0x10
    public byte[] fileConent;   // 0x18

    // RVA: 0x17D8CD8
    public SocketDataVO(string str, byte[] byt)
    {
        json = str;           // 0x17D8CFC
        fileConent = byt;     // 0x17D8CFC
    }
}
