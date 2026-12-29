// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24CD260
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Video;

public class UnityEngine_Video_VideoClipWrap
{
    // RVA: 0x24CCDAC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(VideoClip), typeof(UnityEngine.Object), null);
        L.RegFunction("GetAudioChannelCount", GetAudioChannelCount);
        L.RegFunction("GetAudioSampleRate", GetAudioSampleRate);
        L.RegFunction("GetAudioLanguage", GetAudioLanguage);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("originalPath", get_originalPath, null);
        L.RegVar("frameCount", get_frameCount, null);
        L.RegVar("frameRate", get_frameRate, null);
        L.RegVar("length", get_length, null);
        L.RegVar("width", get_width, null);
        L.RegVar("height", get_height, null);
        L.RegVar("pixelAspectRatioNumerator", get_pixelAspectRatioNumerator, null);
        L.RegVar("pixelAspectRatioDenominator", get_pixelAspectRatioDenominator, null);
        L.RegVar("sRGB", get_sRGB, null);
        L.RegVar("audioTrackCount", get_audioTrackCount, null);
        L.EndClass();
    }

    // RVA: 0x24CB3D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAudioChannelCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoClip obj = (VideoClip)ToLua.CheckObject<VideoClip>(L, 1);
            ushort arg0 = (ushort)LuaDLL.luaL_checknumber(L, 2);
            ushort ret = obj.GetAudioChannelCount(arg0);
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CB5EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAudioSampleRate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoClip obj = (VideoClip)ToLua.CheckObject<VideoClip>(L, 1);
            ushort arg0 = (ushort)LuaDLL.luaL_checknumber(L, 2);
            uint ret = obj.GetAudioSampleRate(arg0);
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CB804
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAudioLanguage(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VideoClip obj = (VideoClip)ToLua.CheckObject<VideoClip>(L, 1);
            ushort arg0 = (ushort)LuaDLL.luaL_checknumber(L, 2);
            string ret = obj.GetAudioLanguage(arg0);
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CBA1C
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
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24CBC60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_originalPath(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((VideoClip)o).originalPath;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index originalPath on a nil value"); }
    }

    // RVA: 0x24CBE18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ulong ret = ((VideoClip)o).frameCount;
            LuaDLL.tolua_pushuint64(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index frameCount on a nil value"); }
    }

    // RVA: 0x24CBFD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            double ret = ((VideoClip)o).frameRate;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index frameRate on a nil value"); }
    }

    // RVA: 0x24CC194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_length(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            double ret = ((VideoClip)o).length;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index length on a nil value"); }
    }

    // RVA: 0x24CC358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_width(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            uint ret = ((VideoClip)o).width;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index width on a nil value"); }
    }

    // RVA: 0x24CC510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            uint ret = ((VideoClip)o).height;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x24CC6C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelAspectRatioNumerator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            uint ret = ((VideoClip)o).pixelAspectRatioNumerator;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelAspectRatioNumerator on a nil value"); }
    }

    // RVA: 0x24CC880
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelAspectRatioDenominator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            uint ret = ((VideoClip)o).pixelAspectRatioDenominator;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelAspectRatioDenominator on a nil value"); }
    }

    // RVA: 0x24CCA38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sRGB(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((VideoClip)o).sRGB;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sRGB on a nil value"); }
    }

    // RVA: 0x24CCBF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_audioTrackCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ushort ret = ((VideoClip)o).audioTrackCount;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index audioTrackCount on a nil value"); }
    }

}
