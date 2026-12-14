// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20B0220
using System;
using LuaInterface;
using Oz.Utility;
using UnityEngine;

public class Oz_Utility_AnimUtilWrap
{
    // RVA: 0x20B00E8
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("AnimUtil");
        L.RegFunction("GetAnimState", GetAnimState);
        L.RegFunction("SetAnimTime", SetAnimTime);
        L.RegFunction("SetAnimSpeed", SetAnimSpeed);
        L.EndStaticLibs();
    }

    // RVA: 0x20AFAE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAnimState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animation arg0 = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            string arg1 = ToLua.CheckString(L, 2);
            AnimationState arg2 = AnimUtil.GetAnimState(arg0, arg1);
            ToLua.PushSealed(L, arg2);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AFCD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAnimTime(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animation arg0 = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            string arg1 = ToLua.CheckString(L, 2);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 3);
            AnimUtil.SetAnimTime(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AFEDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAnimSpeed(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animation arg0 = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            string arg1 = ToLua.CheckString(L, 2);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 3);
            AnimUtil.SetAnimSpeed(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
