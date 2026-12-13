// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类（global 命名空间）
//  来源：dump_model.json + IDA ARM64（wrap-samples.json）
// =============================================================================

using LuaInterface;

public class UnityEngine_SleepTimeoutWrap
{
    // RVA: 0x16D8AC0
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("SleepTimeout");
        L.RegConstant("NeverSleep", -1.0);
        L.RegConstant("SystemSetting", -2.0);
        L.EndStaticLibs();
    }

    // RVA: 0x16D8B60
    public UnityEngine_SleepTimeoutWrap() : base() { }
}
