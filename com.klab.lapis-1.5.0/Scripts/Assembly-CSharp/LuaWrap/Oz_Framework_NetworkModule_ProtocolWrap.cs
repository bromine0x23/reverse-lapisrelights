// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x25B5D44
using System;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_ProtocolWrap
{
    // RVA: 0x25B5A8C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Protocol), typeof(object), null);
        L.RegFunction("SetEncryptType", SetEncryptType);
        L.RegFunction("Pack", Pack);
        L.RegFunction("Parser", Parser);
        L.RegFunction("ParserOutput", ParserOutput);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Encrypt", get_Encrypt, null);
        L.RegVar("EncryptKey", get_EncryptKey, set_EncryptKey);
        L.EndClass();
    }

    // RVA: 0x25B4B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEncryptType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Protocol obj = (Protocol)ToLua.CheckObject<Protocol>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.SetEncryptType(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B4D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pack(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Protocol obj = (Protocol)ToLua.CheckObject<Protocol>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            long arg1 = LuaDLL.tolua_checkint64(L, 3);
            long arg2 = LuaDLL.tolua_checkint64(L, 4);
            byte[] arg3 = ToLua.CheckByteBuffer(L, 5);
            byte[] arg4 = obj.Pack(arg0, arg1, arg2, arg3);
            ToLua.Push(L, arg4);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B4FC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Parser(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Protocol obj = (Protocol)ToLua.CheckObject<Protocol>(L, 1);
            Channel arg0 = (Channel)ToLua.CheckObject<Channel>(L, 2);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 3);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 4);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 5);
            bool arg4 = obj.Parser(arg0, arg1, ref arg2, arg3);
            LuaDLL.lua_pushboolean(L, arg4);
            LuaDLL.lua_pushinteger(L, arg2);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B5294
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ParserOutput(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Protocol obj = (Protocol)ToLua.CheckObject<Protocol>(L, 1);
            Channel arg0 = (Channel)ToLua.CheckObject<Channel>(L, 2);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 3);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 4);
            int arg3 = (int)LuaDLL.luaL_checknumber(L, 5);
            PackData arg4 = obj.ParserOutput(arg0, arg1, ref arg2, arg3);
            ToLua.PushObject(L, arg4);
            LuaDLL.lua_pushinteger(L, arg2);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25B5568
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Encrypt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Protocol)o).Encrypt);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Encrypt on a nil value"); }
    }

    // RVA: 0x25B5724
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EncryptKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((Protocol)o).EncryptKey;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EncryptKey on a nil value"); }
    }

    // RVA: 0x25B58E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EncryptKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Protocol)o).EncryptKey = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EncryptKey on a nil value"); }
    }
}
