// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1EE9E98
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_AnimationClipWrap
{
    // RVA: 0x1EE97E8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AnimationClip), typeof(Motion), null);
        L.RegFunction("SampleAnimation", SampleAnimation);
        L.RegFunction("SetCurve", SetCurve);
        L.RegFunction("EnsureQuaternionContinuity", EnsureQuaternionContinuity);
        L.RegFunction("ClearCurves", ClearCurves);
        L.RegFunction("AddEvent", AddEvent);
        L.RegFunction("New", _CreateUnityEngine_AnimationClip);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("length", get_length, null);
        L.RegVar("frameRate", get_frameRate, set_frameRate);
        L.RegVar("wrapMode", get_wrapMode, set_wrapMode);
        L.RegVar("localBounds", get_localBounds, set_localBounds);
        L.RegVar("legacy", get_legacy, set_legacy);
        L.RegVar("humanMotion", get_humanMotion, null);
        L.RegVar("empty", get_empty, null);
        L.RegVar("hasGenericRootTransform", get_hasGenericRootTransform, null);
        L.RegVar("hasMotionFloatCurves", get_hasMotionFloatCurves, null);
        L.RegVar("hasMotionCurves", get_hasMotionCurves, null);
        L.RegVar("hasRootCurves", get_hasRootCurves, null);
        L.RegVar("events", get_events, set_events);
        L.EndClass();
    }

    // RVA: 0x1EE6C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_AnimationClip(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.AnimationClip.New");
            ToLua.PushSealed(L, new AnimationClip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EE6E2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SampleAnimation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            AnimationClip obj = (AnimationClip)ToLua.CheckObject(L, 1, typeof(AnimationClip));
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.SampleAnimation(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EE707C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCurve(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            AnimationClip obj = (AnimationClip)ToLua.CheckObject(L, 1, typeof(AnimationClip));
            string arg0 = ToLua.CheckString(L, 2);
            Type arg1 = ToLua.CheckMonoType(L, 3);
            string arg2 = ToLua.CheckString(L, 4);
            AnimationCurve arg3 = (AnimationCurve)ToLua.CheckObject<AnimationCurve>(L, 5);
            obj.SetCurve(arg0, arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EE72F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnsureQuaternionContinuity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AnimationClip obj = (AnimationClip)ToLua.CheckObject(L, 1, typeof(AnimationClip));
            obj.EnsureQuaternionContinuity();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EE749C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearCurves(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AnimationClip obj = (AnimationClip)ToLua.CheckObject(L, 1, typeof(AnimationClip));
            obj.ClearCurves();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EE7644
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AnimationClip obj = (AnimationClip)ToLua.CheckObject(L, 1, typeof(AnimationClip));
            AnimationEvent arg0 = (AnimationEvent)ToLua.CheckObject(L, 2, typeof(AnimationEvent));
            obj.AddEvent(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EE7858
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

    // RVA: 0x1EE7A9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_length(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationClip)o).length;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index length on a nil value"); }
    }

    // RVA: 0x1EE7C60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_frameRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationClip)o).frameRate;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index frameRate on a nil value"); }
    }

    // RVA: 0x1EE8F18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_frameRate(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationClip)o).frameRate = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index frameRate on a nil value"); }
    }

    // RVA: 0x1EE7E24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wrapMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            WrapMode ret = ((AnimationClip)o).wrapMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x1EE90D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wrapMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationClip)o).wrapMode = (WrapMode)ToLua.CheckObject(L, 2, typeof(WrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x1EE7FD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localBounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Bounds ret = ((AnimationClip)o).localBounds;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index localBounds on a nil value"); }
    }

    // RVA: 0x1EE92D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_localBounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationClip)o).localBounds = ToLua.ToBounds(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index localBounds on a nil value"); }
    }

    // RVA: 0x1EE817C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_legacy(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationClip)o).legacy;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index legacy on a nil value"); }
    }

    // RVA: 0x1EE9490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_legacy(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationClip)o).legacy = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index legacy on a nil value"); }
    }

    // RVA: 0x1EE8334
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_humanMotion(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationClip)o).humanMotion;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index humanMotion on a nil value"); }
    }

    // RVA: 0x1EE84EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_empty(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationClip)o).empty;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index empty on a nil value"); }
    }

    // RVA: 0x1EE86A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasGenericRootTransform(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationClip)o).hasGenericRootTransform;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hasGenericRootTransform on a nil value"); }
    }

    // RVA: 0x1EE885C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasMotionFloatCurves(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationClip)o).hasMotionFloatCurves;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hasMotionFloatCurves on a nil value"); }
    }

    // RVA: 0x1EE8A14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasMotionCurves(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationClip)o).hasMotionCurves;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hasMotionCurves on a nil value"); }
    }

    // RVA: 0x1EE8BCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasRootCurves(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationClip)o).hasRootCurves;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hasRootCurves on a nil value"); }
    }

    // RVA: 0x1EE8D84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_events(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AnimationEvent[] ret = ((AnimationClip)o).events;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index events on a nil value"); }
    }

    // RVA: 0x1EE9648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_events(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationClip)o).events = (AnimationEvent[])ToLua.CheckObjectArray<AnimationEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index events on a nil value"); }
    }

}
