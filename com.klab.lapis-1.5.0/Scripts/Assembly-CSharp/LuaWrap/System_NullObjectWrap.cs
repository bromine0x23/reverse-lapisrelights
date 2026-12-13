// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类（global 命名空间）
//  来源：dump_model.json + IDA ARM64（wrap-samples.json）；形态对照 tolua 1.0.7.392
// =============================================================================

using LuaInterface;

public class System_NullObjectWrap
{
    // RVA: 0x1E750F8
    public static void Register(LuaState L)
    {
        // 0x1E75168：name 为字面量 "null"
        L.BeginClass(typeof(NullObject), null, "null");
        L.EndClass();
    }

    // RVA: 0x1E751A0
    public System_NullObjectWrap() : base() { }
}
