// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x239E0F0
using System;
using LuaInterface;
using Oz.Framework.LuaModule;

public class Oz_Framework_LuaModule_LuaClassMonitorWrap
{
    // RVA: 0x239DF74
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("LuaClassMonitor");
        L.RegFunction("Clear", Clear);
        L.RegFunction("AddWatch", AddWatch);
        L.RegFunction("RemoveWatch", RemoveWatch);
        L.RegVar("AliveLuaClass", get_AliveLuaClass, null);
        L.EndStaticLibs();
    }

    // RVA: 0x239D9C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaClassMonitor.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239DB10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddWatch(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            LuaClassMonitor.AddWatch(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239DC78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveWatch(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            LuaClassMonitor.RemoveWatch(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x239DDE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AliveLuaClass(IntPtr L)
    {
        try
        {
            ToLua.PushObject(L, LuaClassMonitor.AliveLuaClass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
