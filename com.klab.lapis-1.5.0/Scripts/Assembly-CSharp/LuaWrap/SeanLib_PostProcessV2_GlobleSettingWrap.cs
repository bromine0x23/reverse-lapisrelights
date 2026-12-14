// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17CBCA8
using System;
using System.Collections.Generic;
using LuaInterface;
using SeanLib.PostProcessV2;
using UnityEngine;

public class SeanLib_PostProcessV2_GlobleSettingWrap
{
    // RVA: 0x17CB928
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("GlobleSetting");
        L.RegFunction("SetResolution", SetResolution);
        L.RegFunction("Enable", Enable);
        L.RegFunction("Disable", Disable);
        L.RegFunction("Get", Get);
        L.RegVar("SettingEnable", get_SettingEnable, set_SettingEnable);
        L.RegVar("HDR", get_HDR, set_HDR);
        L.RegVar("Resolution", get_Resolution, set_Resolution);
        L.RegVar("ResolutionPercent", get_ResolutionPercent, set_ResolutionPercent);
        L.RegVar("OriginResolution", get_OriginResolution, set_OriginResolution);
        L.EndStaticLibs();
    }

    // RVA: 0x17CA358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetResolution(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
            {
                int arg0 = (int)LuaDLL.lua_tonumber(L, 1);
                GlobleSetting.SetResolution(arg0);
                return 0;
            }
            else if (count == 1 && TypeChecker.CheckTypes<Resolution>(L, 1))
            {
                Resolution arg0 = ToLua.CheckValue<Resolution>(L, 1);
                GlobleSetting.SetResolution(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: SeanLib.PostProcessV2.GlobleSetting.SetResolution");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CA638
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Enable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            GlobleSetting.Enable(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CA7A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Disable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            GlobleSetting.Disable(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CA908
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Get(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            bool ret = GlobleSetting.Get(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CAAAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SettingEnable(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, GlobleSetting.SettingEnable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CAC0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HDR(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, GlobleSetting.HDR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CAD68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Resolution(IntPtr L)
    {
        try
        {
            ToLua.PushValue(L, GlobleSetting.Resolution);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CAECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ResolutionPercent(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, GlobleSetting.ResolutionPercent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CB024
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OriginResolution(IntPtr L)
    {
        try
        {
            ToLua.PushValue(L, GlobleSetting.OriginResolution);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CB188
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SettingEnable(IntPtr L)
    {
        try
        {
            GlobleSetting.SettingEnable = (Dictionary<string, bool>)ToLua.CheckObject(L, 2, typeof(Dictionary<string, bool>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CB364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_HDR(IntPtr L)
    {
        try
        {
            GlobleSetting.HDR = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CB4C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Resolution(IntPtr L)
    {
        try
        {
            GlobleSetting.Resolution = ToLua.CheckValue<Resolution>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CB640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ResolutionPercent(IntPtr L)
    {
        try
        {
            GlobleSetting.ResolutionPercent = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CB7A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OriginResolution(IntPtr L)
    {
        try
        {
            GlobleSetting.OriginResolution = ToLua.CheckValue<Resolution>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
