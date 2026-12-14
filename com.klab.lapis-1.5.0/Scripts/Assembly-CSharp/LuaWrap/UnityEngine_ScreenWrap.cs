// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24158F0
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_ScreenWrap
{
    // RVA: 0x24152B4
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("Screen");
        L.RegFunction("SetResolution", SetResolution);
        L.RegVar("width", get_width, null);
        L.RegVar("height", get_height, null);
        L.RegVar("dpi", get_dpi, null);
        L.RegVar("currentResolution", get_currentResolution, null);
        L.RegVar("resolutions", get_resolutions, null);
        L.RegVar("fullScreen", get_fullScreen, set_fullScreen);
        L.RegVar("fullScreenMode", get_fullScreenMode, set_fullScreenMode);
        L.RegVar("safeArea", get_safeArea, null);
        L.RegVar("cutouts", get_cutouts, null);
        L.RegVar("autorotateToPortrait", get_autorotateToPortrait, set_autorotateToPortrait);
        L.RegVar("autorotateToPortraitUpsideDown", get_autorotateToPortraitUpsideDown, set_autorotateToPortraitUpsideDown);
        L.RegVar("autorotateToLandscapeLeft", get_autorotateToLandscapeLeft, set_autorotateToLandscapeLeft);
        L.RegVar("autorotateToLandscapeRight", get_autorotateToLandscapeRight, set_autorotateToLandscapeRight);
        L.RegVar("orientation", get_orientation, set_orientation);
        L.RegVar("sleepTimeout", get_sleepTimeout, set_sleepTimeout);
        L.RegVar("brightness", get_brightness, set_brightness);
        L.EndStaticLibs();
    }

    // RVA: 0x2412E1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetResolution(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 4)
        {
            if (TypeChecker.CheckTypes<bool, int>(L, 3))
            {
                Screen.SetResolution((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), LuaDLL.lua_toboolean(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
            }
            else if (TypeChecker.CheckTypes<FullScreenMode, int>(L, 3))
            {
                Screen.SetResolution((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (FullScreenMode)ToLua.ToObject(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Screen.SetResolution");
            }
        }
        else if (LuaDLL.lua_gettop(L) == 3)
        {
            if (TypeChecker.CheckTypes<bool>(L, 3))
            {
                Screen.SetResolution((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), LuaDLL.lua_toboolean(L, 3));
            }
            else if (TypeChecker.CheckTypes<FullScreenMode>(L, 3))
            {
                Screen.SetResolution((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), (FullScreenMode)ToLua.ToObject(L, 3));
            }
            else
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Screen.SetResolution");
            }
        }
        else
        {
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Screen.SetResolution");
        }
        return 0;
    }

    // RVA: 0x2413368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_width(IntPtr L)
    {
        int ret = Screen.width;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x2413498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        int ret = Screen.height;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x24135C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dpi(IntPtr L)
    {
        float ret = Screen.dpi;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x2413704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_currentResolution(IntPtr L)
    {
        Resolution ret = Screen.currentResolution;
        ToLua.PushValue(L, ret);
        return 1;
    }

    // RVA: 0x2413844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_resolutions(IntPtr L)
    {
        Resolution[] ret = Screen.resolutions;
        ToLua.Push(L, ret);
        return 1;
    }

    // RVA: 0x2413974
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fullScreen(IntPtr L)
    {
        bool ret = Screen.fullScreen;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x24146F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fullScreen(IntPtr L)
    {
        Screen.fullScreen = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

    // RVA: 0x2413AA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fullScreenMode(IntPtr L)
    {
        FullScreenMode ret = Screen.fullScreenMode;
        ToLua.Push(L, ret);
        return 1;
    }

    // RVA: 0x241482C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fullScreenMode(IntPtr L)
    {
        Screen.fullScreenMode = (FullScreenMode)ToLua.CheckObject(L, 2, typeof(FullScreenMode));
        return 0;
    }

    // RVA: 0x2413BEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_safeArea(IntPtr L)
    {
        Rect ret = Screen.safeArea;
        ToLua.PushValue(L, ret);
        return 1;
    }

    // RVA: 0x2413D54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cutouts(IntPtr L)
    {
        Rect[] ret = Screen.cutouts;
        ToLua.Push(L, ret);
        return 1;
    }

    // RVA: 0x2413E84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autorotateToPortrait(IntPtr L)
    {
        bool ret = Screen.autorotateToPortrait;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x24149D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autorotateToPortrait(IntPtr L)
    {
        Screen.autorotateToPortrait = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

    // RVA: 0x2413FB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autorotateToPortraitUpsideDown(IntPtr L)
    {
        bool ret = Screen.autorotateToPortraitUpsideDown;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x2414B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autorotateToPortraitUpsideDown(IntPtr L)
    {
        Screen.autorotateToPortraitUpsideDown = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

    // RVA: 0x24140E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autorotateToLandscapeLeft(IntPtr L)
    {
        bool ret = Screen.autorotateToLandscapeLeft;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x2414C3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autorotateToLandscapeLeft(IntPtr L)
    {
        Screen.autorotateToLandscapeLeft = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

    // RVA: 0x2414214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autorotateToLandscapeRight(IntPtr L)
    {
        bool ret = Screen.autorotateToLandscapeRight;
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x2414D70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autorotateToLandscapeRight(IntPtr L)
    {
        Screen.autorotateToLandscapeRight = LuaDLL.luaL_checkboolean(L, 2);
        return 0;
    }

    // RVA: 0x2414344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_orientation(IntPtr L)
    {
        ScreenOrientation ret = Screen.orientation;
        ToLua.Push(L, ret);
        return 1;
    }

    // RVA: 0x2414EA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_orientation(IntPtr L)
    {
        Screen.orientation = (ScreenOrientation)ToLua.CheckObject(L, 2, typeof(ScreenOrientation));
        return 0;
    }

    // RVA: 0x241448C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sleepTimeout(IntPtr L)
    {
        int ret = Screen.sleepTimeout;
        LuaDLL.lua_pushinteger(L, ret);
        return 1;
    }

    // RVA: 0x241504C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sleepTimeout(IntPtr L)
    {
        Screen.sleepTimeout = (int)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x24145BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_brightness(IntPtr L)
    {
        float ret = Screen.brightness;
        LuaDLL.lua_pushnumber(L, ret);
        return 1;
    }

    // RVA: 0x2415180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_brightness(IntPtr L)
    {
        Screen.brightness = (float)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

}
