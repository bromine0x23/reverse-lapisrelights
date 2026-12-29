// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2395B5C
using System;
using LuaInterface;
using Oz.Framework;

public class Oz_Framework_ConnectableWrap
{
    // RVA: 0x23957E8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Connectable), typeof(object), null);
        L.RegFunction("Connect", Connect);
        L.RegFunction("Disconnect", Disconnect);
        L.RegFunction("Send", Send);
        L.RegFunction("SetEncryptType", SetEncryptType);
        L.RegFunction("SaveSessionKey", SaveSessionKey);
        L.RegFunction("Close", Close);
        L.RegFunction("Flush", Flush);
        L.RegFunction("SetAsLogin", SetAsLogin);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("EncryptKey", get_EncryptKey, set_EncryptKey);
        L.EndClass();
    }

    // RVA: 0x2393F58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Connect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.Connect(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2394178
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Disconnect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
            obj.Disconnect();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239432C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Send(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                byte[] arg2 = ToLua.CheckByteBuffer(L, 4);
                obj.Send(arg0, arg1, arg2);
                return 0;
            }
            else if (count == 5)
            {
                Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                byte[] arg2 = ToLua.CheckByteBuffer(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                obj.Send(arg0, arg1, arg2, arg3);
                return 0;
            }
            else if (count == 6)
            {
                Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                byte[] arg2 = ToLua.CheckByteBuffer(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 6);
                obj.Send(arg0, arg1, arg2, arg3, arg4);
                return 0;
            }
            else if (count == 7)
            {
                Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                byte[] arg2 = ToLua.CheckByteBuffer(L, 4);
                bool arg3 = LuaDLL.luaL_checkboolean(L, 5);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 6);
                bool arg5 = LuaDLL.luaL_checkboolean(L, 7);
                obj.Send(arg0, arg1, arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Framework.Connectable.Send");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2394A70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEncryptType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.SetEncryptType(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2394C74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SaveSessionKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            byte[] arg1 = ToLua.CheckByteBuffer(L, 3);
            bool arg2 = LuaDLL.luaL_checkboolean(L, 4);
            obj.SaveSessionKey(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2394EB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Close(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
            obj.Close();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2395064
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Flush(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
            obj.Flush();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2395218
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAsLogin(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Connectable obj = (Connectable)ToLua.CheckObject<Connectable>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.SetAsLogin(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2395400
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EncryptKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((Connectable)o).EncryptKey;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EncryptKey on a nil value"); }
    }

    // RVA: 0x2395604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EncryptKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Connectable)o).EncryptKey = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EncryptKey on a nil value"); }
    }
}
