// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20B3594
using System;
using LuaInterface;
using Oz.Utility;

public class Oz_Utility_DateTimeUtilWrap
{
    // RVA: 0x20B3348
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("DateTimeUtil");
        L.RegFunction("GetCurrentTime", GetCurrentTime);
        L.RegFunction("IsSameDay", IsSameDay);
        L.RegFunction("GetCurrentDay", GetCurrentDay);
        L.RegVar("S_TimeSice1970", get_S_TimeSice1970, set_S_TimeSice1970);
        L.RegVar("S_TimeHasSet", get_S_TimeHasSet, set_S_TimeHasSet);
        L.RegVar("TimeDifference", get_TimeDifference, null);
        L.EndStaticLibs();
    }

    // RVA: 0x20B2768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurrentTime(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            double arg0 = DateTimeUtil.GetCurrentTime();
            LuaDLL.lua_pushnumber(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B28FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsSameDay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            long arg0 = LuaDLL.tolua_checkint64(L, 1);
            long arg1 = LuaDLL.tolua_checkint64(L, 2);
            bool arg2 = DateTimeUtil.IsSameDay(arg0, arg1);
            LuaDLL.lua_pushboolean(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B2AC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurrentDay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            long arg0 = LuaDLL.tolua_checkint64(L, 1);
            string arg1 = DateTimeUtil.GetCurrentDay(arg0);
            LuaDLL.lua_pushstring(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B2C64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_S_TimeSice1970(IntPtr L)
    {
        try
        {
            ToLua.PushValue(L, DateTimeUtil.S_TimeSice1970);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B2DC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_S_TimeHasSet(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DateTimeUtil.S_TimeHasSet);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B2F20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TimeDifference(IntPtr L)
    {
        try
        {
            int arg0 = DateTimeUtil.TimeDifference;
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B3074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_S_TimeSice1970(IntPtr L)
    {
        try
        {
            DateTimeUtil.S_TimeSice1970 = StackTraits<DateTime>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B31EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_S_TimeHasSet(IntPtr L)
    {
        try
        {
            DateTimeUtil.S_TimeHasSet = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
