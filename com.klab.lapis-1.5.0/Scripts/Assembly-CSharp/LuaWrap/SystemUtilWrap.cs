// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类（global 命名空间）
//  来源：dump_model.json + IDA ARM64（wrap-batch.json）
// =============================================================================

using System;
using LuaInterface;

public class SystemUtilWrap
{
    // RVA: 0x1ACE698
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("SystemUtil");
        L.RegFunction("IsIos13", IsIos13);
        L.EndStaticLibs();
    }

    // RVA: 0x1ACE540
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsIos13(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushboolean(L, SystemUtil.IsIos13());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1ACE748
    public SystemUtilWrap() : base() { }
}
