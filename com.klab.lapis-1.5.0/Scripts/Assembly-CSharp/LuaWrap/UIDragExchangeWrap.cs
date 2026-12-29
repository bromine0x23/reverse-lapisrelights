// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIDragExchangeWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;

public class UIDragExchangeWrap
{
    // RVA: 0x19D79CC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDragExchange), typeof(MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_ListDragExchangeObj", get_m_ListDragExchangeObj,
            set_m_ListDragExchangeObj);
        L.RegVar("IsDragging", get_IsDragging, null);
        L.RegVar("BeginDragEvent", null, set_BeginDragEvent);
        L.RegVar("EndDragEvent", null, set_EndDragEvent);
        L.EndClass();
    }

    // RVA: 0x19D6E5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x19D70A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ListDragExchangeObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIDragExchange)o).m_ListDragExchangeObj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_ListDragExchangeObj on a nil value");
        }
    }

    // RVA: 0x19D7248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsDragging(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((UIDragExchange)o).IsDragging;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index IsDragging on a nil value");
        }
    }

    // RVA: 0x19D7410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ListDragExchangeObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDragExchange)o).m_ListDragExchangeObj =
                (List<UIDragExchangeObject>)ToLua.CheckObject(
                    L, 2, typeof(List<UIDragExchangeObject>));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_ListDragExchangeObj on a nil value");
        }
    }

    // RVA: 0x19D7634
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BeginDragEvent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDragExchange)o).BeginDragEvent =
                (Action<int>)ToLua.CheckDelegate<Action<int>>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index BeginDragEvent on a nil value");
        }
    }

    // RVA: 0x19D7800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EndDragEvent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDragExchange)o).EndDragEvent =
                (Action<int, int>)ToLua.CheckDelegate<Action<int, int>>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index EndDragEvent on a nil value");
        }
    }

    // RVA: 0x19D7C4C
    public UIDragExchangeWrap()
    {
    }
}
