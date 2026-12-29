// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23CD6A4
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_CanvasGroupWrap
{
    // RVA: 0x23CD338
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CanvasGroup), typeof(Component), null);
        L.RegFunction("New", _CreateUnityEngine_CanvasGroup);
        L.RegFunction("IsRaycastLocationValid", IsRaycastLocationValid);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("alpha", get_alpha, set_alpha);
        L.RegVar("interactable", get_interactable, set_interactable);
        L.RegVar("blocksRaycasts", get_blocksRaycasts, set_blocksRaycasts);
        L.RegVar("ignoreParentGroups", get_ignoreParentGroups, set_ignoreParentGroups);
        L.EndClass();
    }

    // RVA: 0x23CBEE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_CanvasGroup(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.CanvasGroup.New");
            ToLua.PushSealed(L, new CanvasGroup());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23CC0A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsRaycastLocationValid(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            CanvasGroup obj = (CanvasGroup)ToLua.CheckObject<CanvasGroup>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            Camera arg1 = (Camera)ToLua.CheckObject<Camera>(L, 3);
            bool ret = obj.IsRaycastLocationValid(arg0, arg1);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23CC328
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

    // RVA: 0x23CC56C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CanvasGroup)o).alpha;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alpha on a nil value"); }
    }

    // RVA: 0x23CC730
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_interactable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((CanvasGroup)o).interactable;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index interactable on a nil value"); }
    }

    // RVA: 0x23CC8E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_blocksRaycasts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((CanvasGroup)o).blocksRaycasts;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blocksRaycasts on a nil value"); }
    }

    // RVA: 0x23CCAA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ignoreParentGroups(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((CanvasGroup)o).ignoreParentGroups;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ignoreParentGroups on a nil value"); }
    }

    // RVA: 0x23CCC58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_alpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasGroup)o).alpha = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alpha on a nil value"); }
    }

    // RVA: 0x23CCE10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_interactable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasGroup)o).interactable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index interactable on a nil value"); }
    }

    // RVA: 0x23CCFC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_blocksRaycasts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasGroup)o).blocksRaycasts = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index blocksRaycasts on a nil value"); }
    }

    // RVA: 0x23CD180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ignoreParentGroups(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasGroup)o).ignoreParentGroups = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ignoreParentGroups on a nil value"); }
    }

}
