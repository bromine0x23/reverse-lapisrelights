// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20AA244
using System;
using LuaInterface;
using Oz.Timeline;
using UnityEngine;

public class Oz_Timeline_EventDataWrap
{
    // RVA: 0x20A9F18
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EventData), typeof(object), null);
        L.RegFunction("ResolveEventArgs", ResolveEventArgs);
        L.RegFunction("New", _CreateOz_Timeline_EventData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("StringValue", get_StringValue, set_StringValue);
        L.RegVar("FloatValue", get_FloatValue, set_FloatValue);
        L.RegVar("IntValue", get_IntValue, set_IntValue);
        L.RegVar("ResolvedObjectValue", get_ResolvedObjectValue, set_ResolvedObjectValue);
        L.EndClass();
    }

    // RVA: 0x20A8D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Timeline_EventData(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Timeline.EventData.New");
            ToLua.PushObject(L, new EventData());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A8F08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResolveEventArgs(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EventData obj = (EventData)ToLua.CheckObject<EventData>(L, 1);
            IExposedPropertyTable arg0 = (IExposedPropertyTable)ToLua.CheckObject<IExposedPropertyTable>(L, 2);
            obj.ResolveEventArgs(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20A90FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_StringValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string arg0 = ((EventData)o).StringValue;
            LuaDLL.lua_pushstring(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index StringValue on a nil value"); }
    }

    // RVA: 0x20A92C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FloatValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((EventData)o).FloatValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FloatValue on a nil value"); }
    }

    // RVA: 0x20A9490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IntValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int arg0 = ((EventData)o).IntValue;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IntValue on a nil value"); }
    }

    // RVA: 0x20A9654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ResolvedObjectValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            UnityEngine.Object arg0 = ((EventData)o).ResolvedObjectValue;
            ToLua.Push(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ResolvedObjectValue on a nil value"); }
    }

    // RVA: 0x20A97F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_StringValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventData)o).StringValue = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index StringValue on a nil value"); }
    }

    // RVA: 0x20A9998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_FloatValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventData)o).FloatValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FloatValue on a nil value"); }
    }

    // RVA: 0x20A9B64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IntValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventData)o).IntValue = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IntValue on a nil value"); }
    }

    // RVA: 0x20A9D30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ResolvedObjectValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EventData)o).ResolvedObjectValue = (UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ResolvedObjectValue on a nil value"); }
    }
}
