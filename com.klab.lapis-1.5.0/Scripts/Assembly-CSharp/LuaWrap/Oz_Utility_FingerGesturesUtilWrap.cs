// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类：Oz.Utility.FingerGesturesUtil
//  来源：dump_model.json + IDA ARM64（fgutilwrap.json）
// =============================================================================

using System;
using LuaInterface;
using Oz.Utility;
using UnityEngine;

public class Oz_Utility_FingerGesturesUtilWrap
{
    // RVA: 0x20B3D48
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("FingerGesturesUtil");
        L.RegFunction("Disable", Disable);
        L.RegFunction("Enable", Enable);
        L.RegFunction("SetScreenRaycasterCamera", SetScreenRaycasterCamera);
        L.RegFunction("SetScreenRaycasterLayerMask", SetScreenRaycasterLayerMask);
        L.RegFunction("GetFingersCount", GetFingersCount);
        L.EndStaticLibs();
    }

    // RVA: 0x20B359C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Disable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            FingerGesturesUtil.Disable();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20B36C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Enable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            FingerGesturesUtil.Enable();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20B37F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScreenRaycasterCamera(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 1)
            {
                object arg = ToLua.ToObject(L, 1);

                if (arg is GameObject)
                {
                    FingerGesturesUtil.SetScreenRaycasterCamera((GameObject)arg);
                    return 0;
                }

                if (arg is Camera)
                {
                    FingerGesturesUtil.SetScreenRaycasterCamera((Camera)arg);
                    return 0;
                }
            }

            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.Utility.FingerGesturesUtil.SetScreenRaycasterCamera");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20B3AA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScreenRaycasterLayerMask(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            FingerGesturesUtil.SetScreenRaycasterLayerMask(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20B3BE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFingersCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            int count = FingerGesturesUtil.GetFingersCount();
            LuaDLL.lua_pushinteger(L, count);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20B3F00
    public Oz_Utility_FingerGesturesUtilWrap() : base() { }
}
