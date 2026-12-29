// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz_Framework_NetworkModule_DispatcherWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.Framework.NetworkModule;

public class Oz_Framework_NetworkModule_DispatcherWrap
{
    // RVA: 0x23A4E3C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dispatcher), null, null);
        L.RegFunction("CreateInstance", CreateInstance);
        L.RegFunction("DestroyInstance", DestroyInstance);
        L.RegFunction("AddObserver", AddObserver);
        L.RegFunction("RemoveObserver", RemoveObserver);
        L.RegFunction("AddCSharpObserver", AddCSharpObserver);
        L.RegFunction("RemoveCSharpObserver", RemoveCSharpObserver);
        L.RegFunction("PushEvent", PushEvent);
        L.RegFunction("PushMsg", PushMsg);
        L.RegFunction("PushMsgTimeOut", PushMsgTimeOut);
        L.RegFunction("Dispatch", Dispatch);
        L.RegFunction("New", _CreateOz_Framework_NetworkModule_Dispatcher);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("OnConnect", get_OnConnect, set_OnConnect);
        L.RegVar("OnDisconnect", get_OnDisconnect, set_OnDisconnect);
        L.RegVar("OnServerError", get_OnServerError, set_OnServerError);
        L.RegVar("m_msg_obs", get_m_msg_obs, set_m_msg_obs);
        L.RegVar("m_msg_csharp", get_m_msg_csharp, set_m_msg_csharp);
        L.RegVar("Instance", get_Instance, null);
        L.RegVar("CmdTypes", get_CmdTypes, null);
        L.RegFunction("DgtMessage", Oz_Framework_NetworkModule_Dispatcher_DgtMessage);
        L.RegFunction("CshapreMessage", Oz_Framework_NetworkModule_Dispatcher_CshapreMessage);
        L.RegFunction("DgtServerError", Oz_Framework_NetworkModule_Dispatcher_DgtServerError);
        L.RegFunction("DgtDisconnect", Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect);
        L.RegFunction("DgtConnect", Oz_Framework_NetworkModule_Dispatcher_DgtConnect);
        L.EndClass();
    }

    // RVA: 0x23A1710
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_NetworkModule_Dispatcher(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 0)
            {
                Dispatcher o = new Dispatcher();
                ToLua.PushObject(L, o);
                return 1;
            }
            return LuaDLL.luaL_throw(
                L,
                "invalid arguments to ctor method: Oz.Framework.NetworkModule.Dispatcher.New");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A18C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateInstance(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Dispatcher.CreateInstance();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A19F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DestroyInstance(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Dispatcher.DestroyInstance();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A1B20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddObserver(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            int k = (int)LuaDLL.luaL_checknumber(L, 2);
            Dispatcher.DgtMessage dgt =
                (Dispatcher.DgtMessage)ToLua.CheckDelegate<Dispatcher.DgtMessage>(L, 3);
            Dispatcher.DgtMessage ret = obj.AddObserver(k, dgt);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A1D60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveObserver(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            int k = (int)LuaDLL.luaL_checknumber(L, 2);
            Dispatcher.DgtMessage dgt =
                (Dispatcher.DgtMessage)ToLua.CheckDelegate<Dispatcher.DgtMessage>(L, 3);
            LuaDLL.lua_pushboolean(L, obj.RemoveObserver(k, dgt));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A1FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCSharpObserver(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            Dispatcher.EventType t =
                (Dispatcher.EventType)ToLua.CheckObject(L, 2, typeof(Dispatcher.EventType));
            Dispatcher.CshapreMessage callback =
                (Dispatcher.CshapreMessage)ToLua.CheckDelegate<Dispatcher.CshapreMessage>(L, 3);
            obj.AddCSharpObserver(t, callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A220C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveCSharpObserver(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            Dispatcher.EventType t =
                (Dispatcher.EventType)ToLua.CheckObject(L, 2, typeof(Dispatcher.EventType));
            LuaDLL.lua_pushboolean(L, obj.RemoveCSharpObserver(t));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A246C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PushEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 6);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            Dispatcher.EventType et =
                (Dispatcher.EventType)ToLua.CheckObject(L, 2, typeof(Dispatcher.EventType));
            bool isSucc = LuaDLL.luaL_checkboolean(L, 3);
            string brief = ToLua.CheckString(L, 4);
            object owner = ToLua.ToVarObject(L, 5);
            Channel chl = (Channel)ToLua.CheckObject<Channel>(L, 6);
            obj.PushEvent(et, isSucc, brief, owner, chl);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A277C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PushMsg(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            Channel chl = (Channel)ToLua.CheckObject<Channel>(L, 2);
            int k = (int)LuaDLL.luaL_checknumber(L, 3);
            byte[] param = ToLua.CheckByteBuffer(L, 4);
            int vGroup = (int)LuaDLL.luaL_checknumber(L, 5);
            obj.PushMsg(chl, k, param, vGroup);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A29F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PushMsgTimeOut(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            int k = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.PushMsgTimeOut(k);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A2BCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispatch(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Dispatcher obj =
                (Dispatcher)ToLua.CheckObject<Dispatcher>(L, 1);
            obj.Dispatch();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A2D54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnConnect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Dispatcher)o).OnConnect);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OnConnect on a nil value");
        }
    }

    // RVA: 0x23A2EF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnDisconnect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Dispatcher)o).OnDisconnect);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OnDisconnect on a nil value");
        }
    }

    // RVA: 0x23A3094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnServerError(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Dispatcher)o).OnServerError);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OnServerError on a nil value");
        }
    }

    // RVA: 0x23A3234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_msg_obs(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed<Dictionary<int, Dispatcher.ObsNode>>(
                L, ((Dispatcher)o).m_msg_obs);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_msg_obs on a nil value");
        }
    }

    // RVA: 0x23A33DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_msg_csharp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed<Dictionary<Dispatcher.EventType, Dispatcher.CshapreMessage>>(
                L, ((Dispatcher)o).m_msg_csharp);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_msg_csharp on a nil value");
        }
    }

    // RVA: 0x23A3584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        ToLua.PushObject(L, Dispatcher.m_inst);
        return 1;
    }

    // RVA: 0x23A36E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CmdTypes(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed<Dictionary<string, Type>>(
                L, ((Dispatcher)o).CmdTypes);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index CmdTypes on a nil value");
        }
    }

    // RVA: 0x23A3888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnConnect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher)o).OnConnect =
                (Dispatcher.DgtConnect)ToLua.CheckDelegate<Dispatcher.DgtConnect>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OnConnect on a nil value");
        }
    }

    // RVA: 0x23A3A54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnDisconnect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher)o).OnDisconnect =
                (Dispatcher.DgtDisconnect)ToLua.CheckDelegate<Dispatcher.DgtDisconnect>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OnDisconnect on a nil value");
        }
    }

    // RVA: 0x23A3C20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnServerError(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher)o).OnServerError =
                (Dispatcher.DgtServerError)ToLua.CheckDelegate<Dispatcher.DgtServerError>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OnServerError on a nil value");
        }
    }

    // RVA: 0x23A3DEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_msg_obs(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher)o).m_msg_obs =
                (Dictionary<int, Dispatcher.ObsNode>)ToLua.CheckObject(
                    L, 2, typeof(Dictionary<int, Dispatcher.ObsNode>));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_msg_obs on a nil value");
        }
    }

    // RVA: 0x23A4010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_msg_csharp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Dispatcher)o).m_msg_csharp =
                (Dictionary<Dispatcher.EventType, Dispatcher.CshapreMessage>)ToLua.CheckObject(
                    L, 2,
                    typeof(Dictionary<Dispatcher.EventType, Dispatcher.CshapreMessage>));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_msg_csharp on a nil value");
        }
    }

    // RVA: 0x23A4234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtMessage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                Dispatcher.DgtMessage d =
                    (Dispatcher.DgtMessage)DelegateTraits<Dispatcher.DgtMessage>.Create(func);
                ToLua.Push(L, d);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                Dispatcher.DgtMessage d =
                    (Dispatcher.DgtMessage)DelegateTraits<Dispatcher.DgtMessage>.Create(func, table);
                ToLua.Push(L, d);
            }
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A449C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_CshapreMessage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                Dispatcher.CshapreMessage d =
                    (Dispatcher.CshapreMessage)DelegateTraits<Dispatcher.CshapreMessage>.Create(func);
                ToLua.Push(L, d);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                Dispatcher.CshapreMessage d =
                    (Dispatcher.CshapreMessage)DelegateTraits<Dispatcher.CshapreMessage>.Create(func, table);
                ToLua.Push(L, d);
            }
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A4704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtServerError(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                Dispatcher.DgtServerError d =
                    (Dispatcher.DgtServerError)DelegateTraits<Dispatcher.DgtServerError>.Create(func);
                ToLua.Push(L, d);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                Dispatcher.DgtServerError d =
                    (Dispatcher.DgtServerError)DelegateTraits<Dispatcher.DgtServerError>.Create(func, table);
                ToLua.Push(L, d);
            }
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A496C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtDisconnect(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                Dispatcher.DgtDisconnect d =
                    (Dispatcher.DgtDisconnect)DelegateTraits<Dispatcher.DgtDisconnect>.Create(func);
                ToLua.Push(L, d);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                Dispatcher.DgtDisconnect d =
                    (Dispatcher.DgtDisconnect)DelegateTraits<Dispatcher.DgtDisconnect>.Create(func, table);
                ToLua.Push(L, d);
            }
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A4BD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Oz_Framework_NetworkModule_Dispatcher_DgtConnect(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                Dispatcher.DgtConnect d =
                    (Dispatcher.DgtConnect)DelegateTraits<Dispatcher.DgtConnect>.Create(func);
                ToLua.Push(L, d);
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                Dispatcher.DgtConnect d =
                    (Dispatcher.DgtConnect)DelegateTraits<Dispatcher.DgtConnect>.Create(func, table);
                ToLua.Push(L, d);
            }
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23A55BC
    public Oz_Framework_NetworkModule_DispatcherWrap()
    {
    }
}
