// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BackTraceKcSupportWrap
//  来源：dump_model.json + IDA ARM64（0x198DFF4 / 0x198DD00 / 0x198DEB8）
// =============================================================================

using System;
using LuaInterface;

public class BackTraceKcSupportWrap
{
    // RVA: 0x198DFF4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BackTraceKcSupport), typeof(object), null);
        L.RegFunction("SetUserIdAndVer", SetUserIdAndVer);
        L.RegFunction("New", _CreateBackTraceKcSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x198DD00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateBackTraceKcSupport(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: BackTraceKcSupport.New");
                return 0;
            }

            BackTraceKcSupport obj = new BackTraceKcSupport();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x198DEB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetUserIdAndVer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            BackTraceKcSupport.SetUserIdAndVer(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x198E180
    public BackTraceKcSupportWrap() { }
}
