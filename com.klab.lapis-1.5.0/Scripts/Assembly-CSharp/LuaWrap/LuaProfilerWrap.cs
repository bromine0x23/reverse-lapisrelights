// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1F83C68
using System;
using System.Collections.Generic;
using LuaInterface;

public class LuaProfilerWrap
{
    // RVA: 0x1F83A88
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("LuaProfiler");
        L.RegFunction("Clear", Clear);
        L.RegFunction("GetID", GetID);
        L.RegFunction("BeginSample", BeginSample);
        L.RegFunction("EndSample", EndSample);
        L.RegVar("list", get_list, set_list);
        L.EndStaticLibs();
    }

    // RVA: 0x1F831A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaProfiler.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F832E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetID(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            LuaDLL.lua_pushinteger(L, LuaProfiler.GetID(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F83480
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BeginSample(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaProfiler.BeginSample((int)LuaDLL.luaL_checknumber(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F83610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EndSample(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaProfiler.EndSample();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F83750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_list(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, LuaProfiler.list);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F838B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_list(IntPtr L)
    {
        try
        {
            LuaProfiler.list = (List<string>)ToLua.CheckObject(L, 2, typeof(List<string>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
