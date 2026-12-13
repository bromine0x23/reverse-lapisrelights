// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_Collections_Generic_KeyValuePairWrap
//  来源：dump_model.json + IDA ARM64（0x234E914 / 0x234E4C4 / 0x234E6EC）
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_KeyValuePairWrap
{
    // RVA: 0x234E914
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(KeyValuePair<,>), null, "KeyValuePair");
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Key", get_Key, null);
        L.RegVar("Value", get_Value, null);
        L.EndClass();
    }

    // RVA: 0x234E4C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Key(IntPtr L)
    {
        try
        {
            object obj = ToLua.ToObject(L, 1);
            object ret = LuaMethodCache.CallSingleMethod("get_Key", obj, Array.Empty<object>());
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234E6EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Value(IntPtr L)
    {
        try
        {
            object obj = ToLua.ToObject(L, 1);
            object ret = LuaMethodCache.CallSingleMethod("get_Value", obj, Array.Empty<object>());
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234EA94
    public System_Collections_Generic_KeyValuePairWrap() { }
}
