// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz_Framework_NetworkModule_NetworkManagerWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.Framework.NetworkModule;
using UnityEngine;

public class Oz_Framework_NetworkModule_NetworkManagerWrap
{
    // RVA: 0x25B30BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Oz.Framework.NetworkModule.NetworkManager), null, null);
        L.RegFunction("SetResVersion", SetResVersion);
        L.RegFunction("RequestHttpOne", RequestHttpOne);
        L.RegFunction("IsServerMsg", IsServerMsg);
        L.RegFunction("GetWebViewNotice", GetWebViewNotice);
        L.RegFunction("GetServerNotice", GetServerNotice);
        L.RegFunction("GetServerList", GetServerList);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("COMMON_KEY", get_COMMON_KEY, set_COMMON_KEY);
        L.RegVar("ERROR_SIGN", get_ERROR_SIGN, set_ERROR_SIGN);
        L.RegVar("ERROR_KICKOFF", get_ERROR_KICKOFF, set_ERROR_KICKOFF);
        L.RegVar("ERROR_CAUTION", get_ERROR_CAUTION, set_ERROR_CAUTION);
        L.RegVar("ERROR_SERVER_ERROR", get_ERROR_SERVER_ERROR, set_ERROR_SERVER_ERROR);
        L.RegVar("ERROR_HTTP1_ERROR", get_ERROR_HTTP1_ERROR, set_ERROR_HTTP1_ERROR);
        L.RegVar("ERROR_RECIEVE_SEND", get_ERROR_RECIEVE_SEND, set_ERROR_RECIEVE_SEND);
        L.RegVar("ERROR_RES_VER", get_ERROR_RES_VER, set_ERROR_RES_VER);
        L.RegVar("ERROR_MAINTAIN", get_ERROR_MAINTAIN, set_ERROR_MAINTAIN);
        L.RegVar("ERROR_FORCE_UPDATE", get_ERROR_FORCE_UPDATE, set_ERROR_FORCE_UPDATE);
        L.RegVar("CONNECT_MSGID", get_CONNECT_MSGID, set_CONNECT_MSGID);
        L.RegVar("LOGIN_MSGID", get_LOGIN_MSGID, set_LOGIN_MSGID);
        L.RegVar("GET_PLAYER_MSGID", get_GET_PLAYER_MSGID, set_GET_PLAYER_MSGID);
        L.RegVar("HEART_MSGID", get_HEART_MSGID, set_HEART_MSGID);
        L.RegVar("TIMEOUT_DURATION", get_TIMEOUT_DURATION, set_TIMEOUT_DURATION);
        L.RegVar("ConnectorGate", get_ConnectorGate, null);
        L.EndClass();
    }

    // RVA: 0x25AF778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetResVersion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string ver = ToLua.CheckString(L, 1);
            Oz.Framework.NetworkModule.NetworkManager.SetResVersion(ver);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AF8E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RequestHttpOne(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 3)
            {
                string msg = ToLua.CheckString(L, 1);
                int group = (int)LuaDLL.luaL_checknumber(L, 2);
                byte[] data = ToLua.CheckByteBuffer(L, 3);
                Oz.Framework.NetworkModule.NetworkManager.RequestHttpOne(
                    msg, group, data, true);
            }
            else if (top == 4)
            {
                string msg = ToLua.CheckString(L, 1);
                int group = (int)LuaDLL.luaL_checknumber(L, 2);
                byte[] data = ToLua.CheckByteBuffer(L, 3);
                bool needAuth = LuaDLL.luaL_checkboolean(L, 4);
                Oz.Framework.NetworkModule.NetworkManager.RequestHttpOne(
                    msg, group, data, needAuth);
            }
            else
            {
                return LuaDLL.luaL_throw(
                    L,
                    "invalid arguments to method: Oz.Framework.NetworkModule.NetworkManager.RequestHttpOne");
            }
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AFC04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsServerMsg(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            NetNodeType st = (NetNodeType)ToLua.CheckObject(
                L, 1, typeof(NetNodeType));
            int msg = (int)LuaDLL.luaL_checknumber(L, 2);
            bool ret = Oz.Framework.NetworkModule.NetworkManager.IsServerMsg(st, msg);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25AFE50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetWebViewNotice(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string url = ToLua.CheckString(L, 1);
            Action<List<WebNoticeDetail>> action =
                (Action<List<WebNoticeDetail>>)ToLua.CheckDelegate<Action<List<WebNoticeDetail>>>(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.GetWebViewNotice(url, action);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetServerNotice(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string domin = ToLua.CheckString(L, 1);
            Action<SerNotice> actionResult =
                (Action<SerNotice>)ToLua.CheckDelegate<Action<SerNotice>>(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.GetServerNotice(domin, actionResult);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B01B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetServerList(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 8);
            string domin = ToLua.CheckString(L, 1);
            string pf = ToLua.CheckString(L, 2);
            string param = ToLua.CheckString(L, 3);
            string ts = ToLua.CheckString(L, 4);
            string cid = ToLua.CheckString(L, 5);
            string sub_cid = ToLua.CheckString(L, 6);
            string ptoken = ToLua.CheckString(L, 7);
            Action<SerInfo> actionResult =
                (Action<SerInfo>)ToLua.CheckDelegate<Action<SerInfo>>(L, 8);
            Oz.Framework.NetworkModule.NetworkManager.GetServerList(
                domin, pf, param, ts, cid, sub_cid, ptoken, actionResult);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0444
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 =
                (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 =
                (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0688
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_COMMON_KEY(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.COMMON_KEY);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B07E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_SIGN(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_SIGN);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0938
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_KICKOFF(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_KICKOFF);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0A90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_CAUTION(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_CAUTION);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_SERVER_ERROR(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_SERVER_ERROR);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0D40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_HTTP1_ERROR(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_HTTP1_ERROR);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0E98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_RECIEVE_SEND(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_RECIEVE_SEND);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B0FF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_RES_VER(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_RES_VER);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1148
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_MAINTAIN(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_MAINTAIN);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B12A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ERROR_FORCE_UPDATE(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(
                L, Oz.Framework.NetworkModule.NetworkManager.ERROR_FORCE_UPDATE);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B13F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CONNECT_MSGID(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(
                L, Oz.Framework.NetworkModule.NetworkManager.CONNECT_MSGID);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LOGIN_MSGID(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(
                L, Oz.Framework.NetworkModule.NetworkManager.LOGIN_MSGID);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B16A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GET_PLAYER_MSGID(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(
                L, Oz.Framework.NetworkModule.NetworkManager.GET_PLAYER_MSGID);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HEART_MSGID(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(
                L, Oz.Framework.NetworkModule.NetworkManager.HEART_MSGID);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TIMEOUT_DURATION(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(
                L, Oz.Framework.NetworkModule.NetworkManager.TIMEOUT_DURATION);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ConnectorGate(IntPtr L)
    {
        try
        {
            ToLua.PushObject(
                L, Oz.Framework.NetworkModule.NetworkManager.ConnectorGate);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1C44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_COMMON_KEY(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.COMMON_KEY = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1D9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_SIGN(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_SIGN = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B1EF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_KICKOFF(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_KICKOFF = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B204C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_CAUTION(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_CAUTION = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B21A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_SERVER_ERROR(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_SERVER_ERROR = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B22FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_HTTP1_ERROR(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_HTTP1_ERROR = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B2454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_RECIEVE_SEND(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_RECIEVE_SEND = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B25AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_RES_VER(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_RES_VER = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B2704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_MAINTAIN(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_MAINTAIN = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B285C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ERROR_FORCE_UPDATE(IntPtr L)
    {
        try
        {
            string value = ToLua.CheckString(L, 2);
            Oz.Framework.NetworkModule.NetworkManager.ERROR_FORCE_UPDATE = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B29B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CONNECT_MSGID(IntPtr L)
    {
        try
        {
            Oz.Framework.NetworkModule.NetworkManager.CONNECT_MSGID =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B2B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LOGIN_MSGID(IntPtr L)
    {
        try
        {
            Oz.Framework.NetworkModule.NetworkManager.LOGIN_MSGID =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B2C84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_GET_PLAYER_MSGID(IntPtr L)
    {
        try
        {
            Oz.Framework.NetworkModule.NetworkManager.GET_PLAYER_MSGID =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B2DEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_HEART_MSGID(IntPtr L)
    {
        try
        {
            Oz.Framework.NetworkModule.NetworkManager.HEART_MSGID =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B2F54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_TIMEOUT_DURATION(IntPtr L)
    {
        try
        {
            Oz.Framework.NetworkModule.NetworkManager.TIMEOUT_DURATION =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x25B39C8
    public Oz_Framework_NetworkModule_NetworkManagerWrap()
    {
    }
}
