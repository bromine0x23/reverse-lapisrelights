// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19AD4D4
using System;
using LuaInterface;
using Oz.Utility;
using UnityEngine;

public class Oz_Utility_ScreenUtilWrap
{
    // RVA: 0x19AD2EC
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("ScreenUtil");
        L.RegFunction("SetOrientation", SetOrientation);
        L.RegFunction("GetOrientation", GetOrientation);
        L.RegVar("lastOrientation", get_lastOrientation, set_lastOrientation);
        L.RegVar("Width", get_Width, null);
        L.RegVar("Height", get_Height, null);
        L.EndStaticLibs();
    }

    // RVA: 0x19AC9E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOrientation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            ScreenUtil.SetOrientation(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ACB7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOrientation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            int arg0 = ScreenUtil.GetOrientation();
            LuaDLL.lua_pushinteger(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ACD04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lastOrientation(IntPtr L)
    {
        try
        {
            ToLua.Push(L, ScreenUtil.lastOrientation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ACE6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Width(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, ScreenUtil.Width);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19ACFC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Height(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, ScreenUtil.Height);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19AD114
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lastOrientation(IntPtr L)
    {
        try
        {
            ScreenUtil.lastOrientation = (ScreenOrientation)ToLua.CheckObject(L, 2, typeof(ScreenOrientation));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
