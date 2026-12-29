// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x238B5C4
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.ActorModule;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class Oz_ActorModule_MotionControllerWrap
{
    // RVA: 0x238B2E8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MotionController), typeof(object), null);
        L.RegFunction("GetClipLength", GetClipLength);
        L.RegFunction("GetAllStateName", GetAllStateName);
        L.RegFunction("New", _CreateOz_ActorModule_MotionController);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("OverrideAnimatorController", get_OverrideAnimatorController, null);
        L.RegVar("RuntimeAnimatorController", get_RuntimeAnimatorController, null);
        L.RegVar("NameToClipLength", get_NameToClipLength, null);
        L.RegVar("OverrideClips", get_OverrideClips, null);
        L.EndClass();
    }

    // RVA: 0x238A600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_MotionController(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 2)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.MotionController.New");
            RuntimeAnimatorController arg0 = (RuntimeAnimatorController)ToLua.CheckObject<RuntimeAnimatorController>(L, 1);
            Dictionary<string, AssetRef> arg1 = (Dictionary<string, AssetRef>)ToLua.CheckObject(L, 2, typeof(Dictionary<string, AssetRef>));
            ToLua.PushObject(L, new MotionController(arg0, arg1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x238A8CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetClipLength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MotionController obj = (MotionController)ToLua.CheckObject<MotionController>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            float arg1 = obj.GetClipLength(arg0);
            LuaDLL.lua_pushnumber(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x238AAC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAllStateName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionController obj = (MotionController)ToLua.CheckObject<MotionController>(L, 1);
            string[] arg0 = obj.GetAllStateName();
            ToLua.Push(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x238AC68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OverrideAnimatorController(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AnimatorOverrideController arg0 = ((MotionController)o).OverrideAnimatorController;
            ToLua.Push(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OverrideAnimatorController on a nil value"); }
    }

    // RVA: 0x238AE08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RuntimeAnimatorController(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RuntimeAnimatorController arg0 = ((MotionController)o).RuntimeAnimatorController;
            ToLua.Push(L, arg0);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RuntimeAnimatorController on a nil value"); }
    }

    // RVA: 0x238AFA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_NameToClipLength(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((MotionController)o).NameToClipLength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index NameToClipLength on a nil value"); }
    }

    // RVA: 0x238B148
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OverrideClips(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((MotionController)o).OverrideClips);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OverrideClips on a nil value"); }
    }
}
