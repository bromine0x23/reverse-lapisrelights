// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1EF5878
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;

public class UnityEngine_AnimatorOverrideControllerWrap
{
    // RVA: 0x1EF54FC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AnimatorOverrideController), typeof(RuntimeAnimatorController), null);
        L.RegFunction("get_Item", get_Item);
        L.RegFunction("set_Item", set_Item);
        L.RegFunction("GetOverrides", GetOverrides);
        L.RegFunction("ApplyOverrides", ApplyOverrides);
        L.RegFunction("New", _CreateUnityEngine_AnimatorOverrideController);
        L.RegVar("this", _this, null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("runtimeAnimatorController", get_runtimeAnimatorController, set_runtimeAnimatorController);
        L.RegVar("overridesCount", get_overridesCount, null);
        L.EndClass();
    }

    // RVA: 0x1EF35C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_AnimatorOverrideController(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                AnimatorOverrideController obj = new AnimatorOverrideController();
                ToLua.Push(L, obj);
                return 1;
            }
            if (count == 1)
            {
                RuntimeAnimatorController arg0 =
                    (RuntimeAnimatorController)ToLua.CheckObject<RuntimeAnimatorController>(L, 1);
                AnimatorOverrideController obj = new AnimatorOverrideController(arg0);
                ToLua.Push(L, obj);
                return 1;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to ctor method: UnityEngine.AnimatorOverrideController.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF383C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                AnimationClip ret = obj[arg0];
                ToLua.PushSealed(L, ret);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<AnimationClip>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                AnimationClip arg0 = (AnimationClip)ToLua.ToObject(L, 2);
                AnimationClip ret = obj[arg0];
                ToLua.PushSealed(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to operator method: UnityEngine.AnimatorOverrideController.this");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF3BF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<string, AnimationClip>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                AnimationClip arg1 = (AnimationClip)ToLua.ToObject(L, 3);
                obj[arg0] = arg1;
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<AnimationClip, AnimationClip>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                AnimationClip arg0 = (AnimationClip)ToLua.ToObject(L, 2);
                AnimationClip arg1 = (AnimationClip)ToLua.ToObject(L, 3);
                obj[arg0] = arg1;
                return 0;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to operator method: UnityEngine.AnimatorOverrideController.this");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF3FE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _this(IntPtr L)
    {
        LuaDLL.lua_pushvalue(L, 1);
        LuaDLL.tolua_bindthis(L, _get_this, _set_this);
        return 1;
    }

    // RVA: 0x1EF4168
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                AnimationClip ret = obj[arg0];
                ToLua.PushSealed(L, ret);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<AnimationClip>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                AnimationClip arg0 = (AnimationClip)ToLua.ToObject(L, 2);
                AnimationClip ret = obj[arg0];
                ToLua.PushSealed(L, ret);
                return 1;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: UnityEngine.AnimatorOverrideController.get_Item");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF4520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<string, AnimationClip>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                AnimationClip arg1 = (AnimationClip)ToLua.ToObject(L, 3);
                obj[arg0] = arg1;
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<AnimationClip, AnimationClip>(L, 2))
            {
                AnimatorOverrideController obj =
                    (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
                AnimationClip arg0 = (AnimationClip)ToLua.ToObject(L, 2);
                AnimationClip arg1 = (AnimationClip)ToLua.ToObject(L, 3);
                obj[arg0] = arg1;
                return 0;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: UnityEngine.AnimatorOverrideController.set_Item");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF490C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOverrides(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AnimatorOverrideController obj =
                (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
            List<KeyValuePair<AnimationClip, AnimationClip>> arg0 =
                (List<KeyValuePair<AnimationClip, AnimationClip>>)ToLua.CheckObject(L, 2,
                    typeof(List<KeyValuePair<AnimationClip, AnimationClip>>));
            obj.GetOverrides(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF4B44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyOverrides(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AnimatorOverrideController obj =
                (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 1);
            IList<KeyValuePair<AnimationClip, AnimationClip>> arg0 =
                (IList<KeyValuePair<AnimationClip, AnimationClip>>)ToLua.CheckObject<IList<KeyValuePair<AnimationClip, AnimationClip>>>(L, 2);
            obj.ApplyOverrides(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF4D38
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

    // RVA: 0x1EF4F7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_runtimeAnimatorController(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RuntimeAnimatorController ret = ((AnimatorOverrideController)o).runtimeAnimatorController;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index runtimeAnimatorController on a nil value"); }
    }

    // RVA: 0x1EF512C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_overridesCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((AnimatorOverrideController)o).overridesCount;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index overridesCount on a nil value"); }
    }

    // RVA: 0x1EF5300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_runtimeAnimatorController(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((AnimatorOverrideController)o).runtimeAnimatorController =
                (RuntimeAnimatorController)ToLua.CheckObject<RuntimeAnimatorController>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index runtimeAnimatorController on a nil value"); }
    }

    // RVA: 0x1EF5878
    public UnityEngine_AnimatorOverrideControllerWrap()
    {
    }
}
