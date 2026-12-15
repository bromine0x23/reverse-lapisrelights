// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz_Framework_NetworkModule_ChannelWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Net.Sockets;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_ChannelWrap
{
    // RVA: 0x23A10B0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Channel), typeof(object), null);
        L.RegFunction("Close", Close);
        L.RegFunction("Recieve", Recieve);
        L.RegFunction("Send", Send);
        L.RegFunction("FlushSend", FlushSend);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_Channel);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_rev_cache_size", get_m_rev_cache_size, set_m_rev_cache_size);
        L.RegVar("Socket", get_Socket, null);
        L.RegVar("Protocol", get_Protocol, null);
        L.RegVar("State", get_State, set_State);
        L.RegVar("RevCacheSize", get_RevCacheSize, set_RevCacheSize);
        L.RegVar("RevCacheOffset", get_RevCacheOffset, set_RevCacheOffset);
        L.RegVar("SendCacheSize", get_SendCacheSize, set_SendCacheSize);
        L.RegVar("ID", get_ID, null);
        L.RegVar("Token", get_Token, set_Token);
        L.RegVar("LocalType", get_LocalType, set_LocalType);
        L.RegVar("RemoteType", get_RemoteType, set_RemoteType);
        L.EndClass();
    }

    // RVA: 0x239E0F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_Channel(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                Socket socket =
                    (Socket)ToLua.CheckObject<Socket>(L, 1);
                Protocol protocol =
                    (Protocol)ToLua.CheckObject<Protocol>(L, 2);
                Channel o = new Channel(socket, protocol);
                ToLua.PushObject(L, o);
                return 1;
            }
            return LuaDLL.luaL_throw(
                L,
                "invalid arguments to ctor method: Oz.Framework.NetworkModule.Channel.New");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x239E388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Close(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 1)
            {
                Channel obj =
                    (Channel)ToLua.CheckObject<Channel>(L, 1);
                obj.Close();
                return 0;
            }
            if (top == 2)
            {
                Channel obj =
                    (Channel)ToLua.CheckObject<Channel>(L, 1);
                string brief = ToLua.CheckString(L, 2);
                obj.Close(brief);
                return 0;
            }
            return LuaDLL.luaL_throw(
                L,
                "invalid arguments to method: Oz.Framework.NetworkModule.Channel.Close");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x239E638
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Recieve(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Channel obj =
                (Channel)ToLua.CheckObject<Channel>(L, 1);
            obj.Recieve();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x239E7C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Send(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 4)
            {
                if (TypeChecker.CheckTypes<long>(L, 4))
                {
                    Channel obj =
                        (Channel)ToLua.CheckObject<Channel>(L, 1);
                    string msg = ToLua.CheckString(L, 2);
                    long group = LuaDLL.tolua_checkint64(L, 3);
                    long pid = LuaDLL.tolua_toint64(L, 4);
                    obj.Send(msg, group, pid);
                    return 0;
                }
                if (TypeChecker.CheckTypes<byte[]>(L, 4))
                {
                    Channel obj =
                        (Channel)ToLua.CheckObject<Channel>(L, 1);
                    string msg = ToLua.CheckString(L, 2);
                    long pid = LuaDLL.tolua_checkint64(L, 3);
                    byte[] body = ToLua.CheckByteBuffer(L, 4);
                    obj.Send(msg, pid, body);
                    return 0;
                }
            }
            else if (top == 5)
            {
                Channel obj =
                    (Channel)ToLua.CheckObject<Channel>(L, 1);
                string msg = ToLua.CheckString(L, 2);
                long group = LuaDLL.tolua_checkint64(L, 3);
                long pid = LuaDLL.tolua_checkint64(L, 4);
                byte[] body = ToLua.CheckByteBuffer(L, 5);
                obj.Send(msg, group, pid, body);
                return 0;
            }
            return LuaDLL.luaL_throw(
                L,
                "invalid arguments to method: Oz.Framework.NetworkModule.Channel.Send");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x239ECE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FlushSend(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Channel obj =
                (Channel)ToLua.CheckObject<Channel>(L, 1);
            obj.FlushSend();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x239EE6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_rev_cache_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Channel)o).m_rev_cache_size);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_rev_cache_size on a nil value");
        }
    }

    // RVA: 0x239F030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Socket(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Channel)o).Socket);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Socket on a nil value");
        }
    }

    // RVA: 0x239F1D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Protocol(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Channel)o).Protocol);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Protocol on a nil value");
        }
    }

    // RVA: 0x239F370
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_State(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Channel)o).State);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index State on a nil value");
        }
    }

    // RVA: 0x239F52C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RevCacheSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Channel)o).RevCacheSize);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RevCacheSize on a nil value");
        }
    }

    // RVA: 0x239F6F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RevCacheOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Channel)o).RevCacheOffset);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RevCacheOffset on a nil value");
        }
    }

    // RVA: 0x239F8B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SendCacheSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Channel)o).SendCacheSize);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index SendCacheSize on a nil value");
        }
    }

    // RVA: 0x239FA78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ID(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Channel)o).ID);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index ID on a nil value");
        }
    }

    // RVA: 0x239FC3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Token(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Channel)o).Token);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Token on a nil value");
        }
    }

    // RVA: 0x239FE00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LocalType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Channel)o).LocalType);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index LocalType on a nil value");
        }
    }

    // RVA: 0x239FFBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RemoteType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Channel)o).RemoteType);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RemoteType on a nil value");
        }
    }

    // RVA: 0x23A0178
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_rev_cache_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).m_rev_cache_size =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_rev_cache_size on a nil value");
        }
    }

    // RVA: 0x23A0344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_State(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).State =
                (Channel.ChannelState)ToLua.CheckObject(
                    L, 2, typeof(Channel.ChannelState));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index State on a nil value");
        }
    }

    // RVA: 0x23A0560
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RevCacheSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).RevCacheSize =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RevCacheSize on a nil value");
        }
    }

    // RVA: 0x23A0734
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RevCacheOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).RevCacheOffset =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RevCacheOffset on a nil value");
        }
    }

    // RVA: 0x23A0900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SendCacheSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).SendCacheSize =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index SendCacheSize on a nil value");
        }
    }

    // RVA: 0x23A0AD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Token(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).Token = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Token on a nil value");
        }
    }

    // RVA: 0x23A0C78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_LocalType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).LocalType =
                (NetNodeType)ToLua.CheckObject(
                    L, 2, typeof(NetNodeType));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index LocalType on a nil value");
        }
    }

    // RVA: 0x23A0E94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RemoteType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Channel)o).RemoteType =
                (NetNodeType)ToLua.CheckObject(
                    L, 2, typeof(NetNodeType));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index RemoteType on a nil value");
        }
    }

    // RVA: 0x23A1708
    public Oz_Framework_NetworkModule_ChannelWrap()
    {
    }
}
