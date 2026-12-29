// Assembly-CSharp 1.5.0 — IDA ARM64
using System;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_Dispatcher_NodeMsgWrap
{
    // RVA: 0x23A6C58
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dispatcher.NodeMsg), typeof(object), null);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_Dispatcher_NodeMsg);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Channel", get_Channel, set_Channel);
        L.RegVar("Key", get_Key, set_Key);
        L.RegVar("Body", get_Body, set_Body);
        L.RegVar("Group", get_Group, set_Group);
        L.RegVar("state", get_state, set_state);
        L.RegVar("BodyString", get_BodyString, null);
        L.EndClass();
    }

    // RVA: 0x23A55C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_Dispatcher_NodeMsg(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                int key = (int)LuaDLL.luaL_checknumber(L, 1);
                int state = (int)LuaDLL.luaL_checknumber(L, 2);
                Dispatcher.NodeMsg o = new Dispatcher.NodeMsg(key, state);
                ToLua.PushObject(L, o);
                return 1;
            }
            if (top == 4)
            {
                Channel chl = (Channel)ToLua.CheckObject<Channel>(L, 1);
                int key = (int)LuaDLL.luaL_checknumber(L, 2);
                byte[] body = ToLua.CheckByteBuffer(L, 3);
                int group = (int)LuaDLL.luaL_checknumber(L, 4);
                Dispatcher.NodeMsg o = new Dispatcher.NodeMsg(chl, key, body, group);
                ToLua.PushObject(L, o);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.NetworkModule.Dispatcher.NodeMsg.New");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A5920
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Channel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Dispatcher.NodeMsg)o).Channel);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Channel on a nil value");
        }
    }

    // RVA: 0x23A5AC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Key(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Dispatcher.NodeMsg)o).Key);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Key on a nil value");
        }
    }

    // RVA: 0x23A5C84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Body(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Dispatcher.NodeMsg)o).Body);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Body on a nil value");
        }
    }

    // RVA: 0x23A5E24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Group(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Dispatcher.NodeMsg)o).Group);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Group on a nil value");
        }
    }

    // RVA: 0x23A5FE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_state(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Dispatcher.NodeMsg)o).state);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index state on a nil value");
        }
    }

    // RVA: 0x23A61AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BodyString(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaByteBuffer bb = ((Dispatcher.NodeMsg)o).BodyString;
            ToLua.Push(L, bb);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index BodyString on a nil value");
        }
    }

    // RVA: 0x23A6368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Channel(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher.NodeMsg)o).Channel = (Channel)ToLua.CheckObject<Channel>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Channel on a nil value");
        }
    }

    // RVA: 0x23A6550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Key(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher.NodeMsg)o).Key = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Key on a nil value");
        }
    }

    // RVA: 0x23A671C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Body(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher.NodeMsg)o).Body = ToLua.CheckByteBuffer(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Body on a nil value");
        }
    }

    // RVA: 0x23A68C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Group(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher.NodeMsg)o).Group = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Group on a nil value");
        }
    }

    // RVA: 0x23A6A8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_state(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher.NodeMsg)o).state = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index state on a nil value");
        }
    }

    // RVA: 0x23A6FF0
    public Oz_Framework_NetworkModule_Dispatcher_NodeMsgWrap()
    {
    }
}
