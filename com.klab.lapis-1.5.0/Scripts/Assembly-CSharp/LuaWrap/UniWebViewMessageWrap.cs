// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UniWebViewMessageWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;

public class UniWebViewMessageWrap
{
    // RVA: 0x18AA194
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UniWebViewMessage), null, null);
        L.RegFunction("New", _CreateUniWebViewMessage);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("RawMessage", get_RawMessage, null);
        L.RegVar("Scheme", get_Scheme, null);
        L.RegVar("Path", get_Path, null);
        L.RegVar("Args", get_Args, null);
        L.EndClass();
    }

    // RVA: 0x18A9894
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUniWebViewMessage(IntPtr L)
    {
        int count = LuaDLL.lua_gettop(L);
        if (count == 0)
        {
            UniWebViewMessage obj = new UniWebViewMessage();
            ToLua.PushValue<UniWebViewMessage>(L, obj);
            return 1;
        }
        if (count == 1)
        {
            string rawMessage = ToLua.CheckString(L, 1);
            UniWebViewMessage obj = new UniWebViewMessage(rawMessage);
            ToLua.PushValue<UniWebViewMessage>(L, obj);
            return 1;
        }

        return LuaDLL.luaL_throw(
            L, "invalid arguments to ctor method: UniWebViewMessage.New");
    }

    // RVA: 0x18A9AC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RawMessage(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((UniWebViewMessage)o).RawMessage;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RawMessage on a nil value");
        }
    }

    // RVA: 0x18A9C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Scheme(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((UniWebViewMessage)o).Scheme;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Scheme on a nil value");
        }
    }

    // RVA: 0x18A9E3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Path(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((UniWebViewMessage)o).Path;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Path on a nil value");
        }
    }

    // RVA: 0x18A9FF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Args(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            System.Collections.Generic.Dictionary<string, string> ret =
                ((UniWebViewMessage)o).Args;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Args on a nil value");
        }
    }

    // RVA: 0x18AA3D4
    public UniWebViewMessageWrap()
    {
    }
}
