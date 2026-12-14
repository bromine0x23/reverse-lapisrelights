// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16EF7C8
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_TimeWrap
{
    // RVA: 0x16EF16C
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("Time");
        L.RegVar("time", get_time, null);
        L.RegVar("timeSinceLevelLoad", get_timeSinceLevelLoad, null);
        L.RegVar("deltaTime", get_deltaTime, null);
        L.RegVar("fixedTime", get_fixedTime, null);
        L.RegVar("unscaledTime", get_unscaledTime, null);
        L.RegVar("fixedUnscaledTime", get_fixedUnscaledTime, null);
        L.RegVar("unscaledDeltaTime", get_unscaledDeltaTime, null);
        L.RegVar("fixedUnscaledDeltaTime", get_fixedUnscaledDeltaTime, null);
        L.RegVar("fixedDeltaTime", get_fixedDeltaTime, set_fixedDeltaTime);
        L.RegVar("maximumDeltaTime", get_maximumDeltaTime, set_maximumDeltaTime);
        L.RegVar("smoothDeltaTime", get_smoothDeltaTime, null);
        L.RegVar("maximumParticleDeltaTime", get_maximumParticleDeltaTime, set_maximumParticleDeltaTime);
        L.RegVar("timeScale", get_timeScale, set_timeScale);
        L.RegVar("frameCount", get_frameCount, null);
        L.RegVar("renderedFrameCount", get_renderedFrameCount, null);
        L.RegVar("realtimeSinceStartup", get_realtimeSinceStartup, null);
        L.RegVar("captureDeltaTime", get_captureDeltaTime, set_captureDeltaTime);
        L.RegVar("captureFramerate", get_captureFramerate, set_captureFramerate);
        L.RegVar("inFixedTimeStep", get_inFixedTimeStep, null);
        L.EndStaticLibs();
    }

    // RVA: 0x16ED2F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        float ret = Time.time;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16ED42C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeSinceLevelLoad(IntPtr L)
    {
        float ret = Time.timeSinceLevelLoad;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16ED568
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deltaTime(IntPtr L)
    {
        float ret = Time.deltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16ED6A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fixedTime(IntPtr L)
    {
        float ret = Time.fixedTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16ED7E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_unscaledTime(IntPtr L)
    {
        float ret = Time.unscaledTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16ED91C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fixedUnscaledTime(IntPtr L)
    {
        float ret = Time.fixedUnscaledTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EDA58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_unscaledDeltaTime(IntPtr L)
    {
        float ret = Time.unscaledDeltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EDB94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fixedUnscaledDeltaTime(IntPtr L)
    {
        float ret = Time.fixedUnscaledDeltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EDCD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fixedDeltaTime(IntPtr L)
    {
        float ret = Time.fixedDeltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EEA34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fixedDeltaTime(IntPtr L)
    {
        Time.fixedDeltaTime = (float)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x16EDE0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maximumDeltaTime(IntPtr L)
    {
        float ret = Time.maximumDeltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EEB68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maximumDeltaTime(IntPtr L)
    {
        Time.maximumDeltaTime = (float)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x16EDF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_smoothDeltaTime(IntPtr L)
    {
        float ret = Time.smoothDeltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EE084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maximumParticleDeltaTime(IntPtr L)
    {
        float ret = Time.maximumParticleDeltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EEC9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maximumParticleDeltaTime(IntPtr L)
    {
        Time.maximumParticleDeltaTime = (float)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x16EE1C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeScale(IntPtr L)
    {
        float ret = Time.timeScale;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EEDD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeScale(IntPtr L)
    {
        Time.timeScale = (float)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x16EE2FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameCount(IntPtr L)
    {
        int ret = Time.frameCount;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x16EE42C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderedFrameCount(IntPtr L)
    {
        int ret = Time.renderedFrameCount;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x16EE55C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_realtimeSinceStartup(IntPtr L)
    {
        float ret = Time.realtimeSinceStartup;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EE698
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_captureDeltaTime(IntPtr L)
    {
        float ret = Time.captureDeltaTime;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x16EEF04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_captureDeltaTime(IntPtr L)
    {
        Time.captureDeltaTime = (float)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x16EE7D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_captureFramerate(IntPtr L)
    {
        int ret = Time.captureFramerate;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x16EF038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_captureFramerate(IntPtr L)
    {
        Time.captureFramerate = (int)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x16EE904
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inFixedTimeStep(IntPtr L)
    {
        bool ret = Time.inFixedTimeStep;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

}
