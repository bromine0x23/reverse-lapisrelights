// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类（global 命名空间）
//  来源：dump_model.json + IDA ARM64（wrap-samples.json）
// =============================================================================

using LuaInterface;

public class UnityEngine_CoroutineWrap
{
    // RVA: 0x23DF338
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.Coroutine), null, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x23DF420
    public UnityEngine_CoroutineWrap() : base() { }
}
