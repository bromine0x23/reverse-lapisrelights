// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1EED578
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_AnimationStateWrap
{
    // RVA: 0x1EECED4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AnimationState), typeof(TrackedReference), null);
        L.RegFunction("AddMixingTransform", AddMixingTransform);
        L.RegFunction("RemoveMixingTransform", RemoveMixingTransform);
        L.RegFunction("New", _CreateUnityEngine_AnimationState);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("enabled", get_enabled, set_enabled);
        L.RegVar("weight", get_weight, set_weight);
        L.RegVar("wrapMode", get_wrapMode, set_wrapMode);
        L.RegVar("time", get_time, set_time);
        L.RegVar("normalizedTime", get_normalizedTime, set_normalizedTime);
        L.RegVar("speed", get_speed, set_speed);
        L.RegVar("normalizedSpeed", get_normalizedSpeed, set_normalizedSpeed);
        L.RegVar("length", get_length, null);
        L.RegVar("layer", get_layer, set_layer);
        L.RegVar("clip", get_clip, null);
        L.RegVar("name", get_name, set_name);
        L.RegVar("blendMode", get_blendMode, set_blendMode);
        L.EndClass();
    }

    // RVA: 0x1EE9EA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_AnimationState(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.AnimationState.New");
            ToLua.PushSealed(L, new AnimationState());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEA060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddMixingTransform(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 3)
            {
                AnimationState obj = (AnimationState)ToLua.CheckObject(L, 1, typeof(AnimationState));
                Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                obj.AddMixingTransform(arg0, arg1);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                AnimationState obj = (AnimationState)ToLua.CheckObject(L, 1, typeof(AnimationState));
                Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                obj.AddMixingTransform(arg0);
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AnimationState.AddMixingTransform");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEA438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveMixingTransform(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AnimationState obj = (AnimationState)ToLua.CheckObject(L, 1, typeof(AnimationState));
            Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
            obj.RemoveMixingTransform(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEA654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TrackedReference arg0 = (TrackedReference)ToLua.ToObject(L, 1);
            TrackedReference arg1 = (TrackedReference)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEA868
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((AnimationState)o).enabled;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enabled on a nil value"); }
    }

    // RVA: 0x1EEBD24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).enabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enabled on a nil value"); }
    }

    // RVA: 0x1EEAA20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_weight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationState)o).weight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index weight on a nil value"); }
    }

    // RVA: 0x1EEBEDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_weight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).weight = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index weight on a nil value"); }
    }

    // RVA: 0x1EEABE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wrapMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            WrapMode ret = ((AnimationState)o).wrapMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x1EEC094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wrapMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).wrapMode = (WrapMode)ToLua.CheckObject(L, 2, typeof(WrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x1EEAD94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationState)o).time;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index time on a nil value"); }
    }

    // RVA: 0x1EEC29C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_time(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).time = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index time on a nil value"); }
    }

    // RVA: 0x1EEAF58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationState)o).normalizedTime;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedTime on a nil value"); }
    }

    // RVA: 0x1EEC454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_normalizedTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).normalizedTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedTime on a nil value"); }
    }

    // RVA: 0x1EEB11C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_speed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationState)o).speed;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index speed on a nil value"); }
    }

    // RVA: 0x1EEC60C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_speed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).speed = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index speed on a nil value"); }
    }

    // RVA: 0x1EEB2E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedSpeed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationState)o).normalizedSpeed;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedSpeed on a nil value"); }
    }

    // RVA: 0x1EEC7C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_normalizedSpeed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).normalizedSpeed = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index normalizedSpeed on a nil value"); }
    }

    // RVA: 0x1EEB4A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_length(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((AnimationState)o).length;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index length on a nil value"); }
    }

    // RVA: 0x1EEB668
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AnimationState)o).layer;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index layer on a nil value"); }
    }

    // RVA: 0x1EEC97C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_layer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).layer = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index layer on a nil value"); }
    }

    // RVA: 0x1EEB820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clip(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AnimationClip ret = ((AnimationState)o).clip;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index clip on a nil value"); }
    }

    // RVA: 0x1EEB9BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((AnimationState)o).name;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x1EECB34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).name = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index name on a nil value"); }
    }

    // RVA: 0x1EEBB74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_blendMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            AnimationBlendMode ret = ((AnimationState)o).blendMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blendMode on a nil value"); }
    }

    // RVA: 0x1EECCCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_blendMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimationState)o).blendMode = (AnimationBlendMode)ToLua.CheckObject(L, 2, typeof(AnimationBlendMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blendMode on a nil value"); }
    }

}
