// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SocketDataVO（全局命名空间）
//  来源：dump_model.json + IDA ARM64（debug-socket.json）
// =============================================================================

public class SocketDataVO
{
    public string json;        // 0x10
    public byte[] fileConent;  // 0x18

    // RVA: 0x17D8CD8
    public SocketDataVO(string str, byte[] byt) : base()
    {
        json = str;
        fileConent = byt;
    }
}
