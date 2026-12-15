// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz_Framework_NetworkModule_GrpcConnectorWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;
using Oz.Framework.NetworkModule;
using UnityEngine;

public class Oz_Framework_NetworkModule_GrpcConnectorWrap
{
    // RVA: 0x25AF0C0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Oz.Framework.NetworkModule.GrpcConnector),
            typeof(Oz.Framework.Connectable), null);
        L.RegFunction("SetDebugTime", SetDebugTime);
        L.RegFunction("SetResVersion", SetResVersion);
        L.RegFunction("SetAsLogin", SetAsLogin);
        L.RegFunction("SaveSessionKey", SaveSessionKey);
        L.RegFunction("Connect", Connect);
        L.RegFunction("Disconnect", Disconnect);
        L.RegFunction("Send", Send);
        L.RegFunction("SetEncryptType", SetEncryptType);
        L.RegFunction("Close", Close);
        L.RegFunction("Flush", Flush);
        L.RegFunction("SendPackUrlRequest", SendPackUrlRequest);
        L.RegFunction("FetchVersion", FetchVersion);
        L.RegFunction("FetchSout", FetchSout);
        L.RegFunction("FetchSoutToken", FetchSoutToken);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_GrpcConnector);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("AutoReconnect", get_AutoReconnect, set_AutoReconnect);
        L.RegVar("m_protocol", get_m_protocol, set_m_protocol);
        L.RegVar("LuaVersion", get_LuaVersion, set_LuaVersion);
        L.RegVar("IsLogin", get_IsLogin, null);
        L.RegVar("EncryptKey", get_EncryptKey, set_EncryptKey);
        L.EndClass();
    }

    // RVA: 0x25ABD2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_GrpcConnector(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 4)
            {
                Protocol prot = (Protocol)ToLua.CheckObject<Protocol>(L, 1);
                string ver = ToLua.CheckString(L, 2);
                string platform = ToLua.CheckString(L, 3);
                string lang = ToLua.CheckString(L, 4);
                GrpcConnector obj = new GrpcConnector(prot, ver, platform, lang);
                ToLua.PushObject(L, obj);
                return 1;
            }
            return LuaDLL.luaL_throw(
                L,
                "invalid arguments to ctor method: Oz.Framework.NetworkModule.GrpcConnector.New");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25ABFB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDebugTime(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            long debugTime = LuaDLL.tolua_checkint64(L, 2);
            obj.SetDebugTime(debugTime);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AC180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetResVersion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            string ver = ToLua.CheckString(L, 2);
            obj.SetResVersion(ver);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AC324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAsLogin(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            string playerId = ToLua.CheckString(L, 2);
            obj.SetAsLogin(playerId);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AC50C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SaveSessionKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            string resKey = ToLua.CheckString(L, 2);
            byte[] randomBytes = ToLua.CheckByteBuffer(L, 3);
            bool isCached = LuaDLL.luaL_checkboolean(L, 4);
            obj.SaveSessionKey(resKey, randomBytes, isCached);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AC748
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Connect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            string ip = ToLua.CheckString(L, 2);
            int port = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.Connect(ip, port);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AC968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Disconnect(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 1)
            {
                GrpcConnector obj =
                    (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
                obj.Disconnect();
            }
            else if (top == 2)
            {
                GrpcConnector obj =
                    (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
                string err = ToLua.CheckString(L, 2);
                obj.Disconnect(err);
            }
            else
            {
                return LuaDLL.luaL_throw(
                    L,
                    "invalid arguments to method: Oz.Framework.NetworkModule.GrpcConnector.Disconnect");
            }
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25ACC44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Send(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top < 4 || top > 7)
            {
                return LuaDLL.luaL_throw(
                    L,
                    "invalid arguments to method: Oz.Framework.NetworkModule.GrpcConnector.Send");
            }
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            string msg = ToLua.CheckString(L, 2);
            int group = (int)LuaDLL.luaL_checknumber(L, 3);
            byte[] body = ToLua.CheckByteBuffer(L, 4);
            if (top == 4)
            {
                obj.Send(msg, group, body, false, true, false);
                return 0;
            }
            bool setTop = LuaDLL.luaL_checkboolean(L, 5);
            if (top == 5)
            {
                obj.Send(msg, group, body, setTop, true, false);
                return 0;
            }
            bool needAuth = LuaDLL.luaL_checkboolean(L, 6);
            if (top == 6)
            {
                obj.Send(msg, group, body, setTop, needAuth, false);
                return 0;
            }
            bool retry = LuaDLL.luaL_checkboolean(L, 7);
            obj.Send(msg, group, body, setTop, needAuth, retry);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AD388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEncryptType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            int type = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.SetEncryptType(type);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AD58C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Close(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            obj.Close();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AD740
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Flush(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            obj.Flush();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AD8F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendPackUrlRequest(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            string[] urls = ToLua.CheckStringArray(L, 2);
            string buildVersion = ToLua.CheckString(L, 3);
            obj.SendPackUrlRequest(urls, buildVersion);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25ADAC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FetchVersion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            obj.FetchVersion();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25ADC48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FetchSout(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            long pid = LuaDLL.tolua_checkint64(L, 2);
            Action<int, string, string> callback =
                (Action<int, string, string>)ToLua.CheckDelegate<Action<int, string, string>>(L, 3);
            obj.FetchSout(pid, callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25ADE64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FetchSoutToken(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GrpcConnector obj =
                (GrpcConnector)ToLua.CheckObject<GrpcConnector>(L, 1);
            long pid = LuaDLL.tolua_checkint64(L, 2);
            Action<string> callback =
                (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 3);
            obj.FetchSoutToken(pid, callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AE080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AutoReconnect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((GrpcConnector)o).AutoReconnect);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index AutoReconnect on a nil value");
        }
    }

    // RVA: 0x25AE248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_protocol(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((GrpcConnector)o).m_protocol);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_protocol on a nil value");
        }
    }

    // RVA: 0x25AE3E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LuaVersion(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((GrpcConnector)o).LuaVersion);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index LuaVersion on a nil value");
        }
    }

    // RVA: 0x25AE5AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLogin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((GrpcConnector)o).IsLogin);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index IsLogin on a nil value");
        }
    }

    // RVA: 0x25AE780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EncryptKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((GrpcConnector)o).EncryptKey);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index EncryptKey on a nil value");
        }
    }

    // RVA: 0x25AE984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_AutoReconnect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GrpcConnector)o).AutoReconnect = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index AutoReconnect on a nil value");
        }
    }

    // RVA: 0x25AEB50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_protocol(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GrpcConnector)o).m_protocol =
                (Protocol)ToLua.CheckObject<Protocol>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_protocol on a nil value");
        }
    }

    // RVA: 0x25AED38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LuaVersion(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GrpcConnector)o).LuaVersion = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index LuaVersion on a nil value");
        }
    }

    // RVA: 0x25AEEDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EncryptKey(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((GrpcConnector)o).EncryptKey = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index EncryptKey on a nil value");
        }
    }

    // RVA: 0x25AF770
    public Oz_Framework_NetworkModule_GrpcConnectorWrap()
    {
    }
}
