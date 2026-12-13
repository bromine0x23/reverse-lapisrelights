// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_Collections_Generic_KeyValuePair_string_stringWrap
//  来源：dump_model.json + IDA ARM64（0x234F25C 等）
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_KeyValuePair_string_stringWrap
{
    // RVA: 0x234F25C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(KeyValuePair<string, string>), null, "KeyValuePair");
        L.RegFunction("ToString", ToString);
        L.RegVar("Key", get_Key, null);
        L.RegVar("Value", get_Value, null);
        L.RegFunction("New", _CreateSystem_Collections_Generic_KeyValuePair_string_string);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x234EA9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_KeyValuePair_string_string(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: System.Collections.Generic.KeyValuePair<string,string>.New");
                return 0;
            }

            KeyValuePair<string, string> obj = new KeyValuePair<string, string>();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234ECDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            KeyValuePair<string, string> obj =
                (KeyValuePair<string, string>)ToLua.ToObject(L, 1);
            ToLua.Push(L, obj.ToString());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234EEE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Key(IntPtr L)
    {
        try
        {
            KeyValuePair<string, string> obj =
                (KeyValuePair<string, string>)ToLua.ToObject(L, 1);
            ToLua.Push(L, obj.Key);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234F0A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Value(IntPtr L)
    {
        try
        {
            KeyValuePair<string, string> obj =
                (KeyValuePair<string, string>)ToLua.ToObject(L, 1);
            ToLua.Push(L, obj.Value);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234F45C
    public System_Collections_Generic_KeyValuePair_string_stringWrap() { }
}
