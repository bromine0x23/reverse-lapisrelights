// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19A9548
using System;
using LuaInterface;
using Oz.Utility;
using UnityEngine;
using UnityEngine.Playables;

public class Oz_Utility_MiscUtilWrap
{
    // RVA: 0x19A9228
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("MiscUtil");
        L.RegFunction("CaptureByCamera", CaptureByCamera);
        L.RegFunction("CapturePicture", CapturePicture);
        L.RegFunction("CaptureTexture", CaptureTexture);
        L.RegFunction("VerticalFlipTexture", VerticalFlipTexture);
        L.RegFunction("CaptureRenderTexture", CaptureRenderTexture);
        L.RegFunction("GraphicsAtTop", GraphicsAtTop);
        L.RegFunction("EnumDirectorUpdateMode", EnumDirectorUpdateMode);
        L.RegFunction("GenRNG", GenRNG);
        L.RegFunction("IsIos", IsIos);
        L.RegVar("isIdle", get_isIdle, set_isIdle);
        L.EndStaticLibs();
    }

    // RVA: 0x19A7F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CaptureByCamera(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera arg0 = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            Texture2D arg2 = MiscUtil.CaptureByCamera(arg0, arg1);
            ToLua.PushSealed(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A8174
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CapturePicture(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera arg0 = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            Camera arg1 = (Camera)ToLua.CheckObject(L, 2, typeof(Camera));
            Texture2D arg2 = MiscUtil.CapturePicture(arg0, arg1);
            ToLua.PushSealed(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A83C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CaptureTexture(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Action<Texture2D> arg0 = (Action<Texture2D>)ToLua.CheckDelegate<Action<Texture2D>>(L, 1);
            MiscUtil.CaptureTexture(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A8558
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int VerticalFlipTexture(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Texture2D arg0 = (Texture2D)ToLua.CheckObject(L, 1, typeof(Texture2D));
            Texture2D arg1 = MiscUtil.VerticalFlipTexture(arg0);
            ToLua.PushSealed(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A8748
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CaptureRenderTexture(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Action<Texture2D> arg0 = (Action<Texture2D>)ToLua.CheckDelegate<Action<Texture2D>>(L, 1);
            MiscUtil.CaptureRenderTexture(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A88DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicsAtTop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool arg0 = MiscUtil.GraphicsAtTop();
            LuaDLL.lua_pushboolean(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A8A64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnumDirectorUpdateMode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            DirectorUpdateMode arg1 = MiscUtil.EnumDirectorUpdateMode(arg0);
            ToLua.Push(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A8C2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenRNG(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            uint arg0 = (uint)LuaDLL.luaL_checknumber(L, 1);
            RNGUtil arg1 = MiscUtil.GenRNG(arg0);
            ToLua.PushObject(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A8DE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsIos(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool arg0 = MiscUtil.IsIos();
            LuaDLL.lua_pushboolean(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A8F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isIdle(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, MiscUtil.isIdle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A90CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isIdle(IntPtr L)
    {
        try
        {
            MiscUtil.isIdle = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
