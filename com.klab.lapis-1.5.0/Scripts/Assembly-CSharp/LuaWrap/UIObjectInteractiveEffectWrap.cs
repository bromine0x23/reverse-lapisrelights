// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1733264
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIObjectInteractiveEffectWrap
{
    // RVA: 0x1732F20
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIObjectInteractiveEffect), typeof(MonoBehaviour), null);
        L.RegFunction("OnPointerDown", OnPointerDown);
        L.RegFunction("OnPointerClick", OnPointerClick);
        L.RegFunction("OnPointerExit", OnPointerExit);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("pointerDownActiveObj", get_pointerDownActiveObj, set_pointerDownActiveObj);
        L.RegVar("pointerDownEffectPrefab", get_pointerDownEffectPrefab, set_pointerDownEffectPrefab);
        L.RegVar("pointerDownActiveObjScale", get_pointerDownActiveObjScale, set_pointerDownActiveObjScale);
        L.EndClass();
    }

    // RVA: 0x1731C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerDown(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIObjectInteractiveEffect obj = (UIObjectInteractiveEffect)ToLua.CheckObject<UIObjectInteractiveEffect>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerDown(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1731E58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerClick(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIObjectInteractiveEffect obj = (UIObjectInteractiveEffect)ToLua.CheckObject<UIObjectInteractiveEffect>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerClick(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1732044
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerExit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIObjectInteractiveEffect obj = (UIObjectInteractiveEffect)ToLua.CheckObject<UIObjectInteractiveEffect>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerExit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1732230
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

    // RVA: 0x1732474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerDownActiveObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((UIObjectInteractiveEffect)o).pointerDownActiveObj;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDownActiveObj on a nil value"); }
    }

    // RVA: 0x173261C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerDownEffectPrefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject ret = ((UIObjectInteractiveEffect)o).pointerDownEffectPrefab;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDownEffectPrefab on a nil value"); }
    }

    // RVA: 0x17327C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pointerDownActiveObjScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((UIObjectInteractiveEffect)o).pointerDownActiveObjScale;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDownActiveObjScale on a nil value"); }
    }

    // RVA: 0x1732968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerDownActiveObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIObjectInteractiveEffect)o).pointerDownActiveObj =
                (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDownActiveObj on a nil value"); }
    }

    // RVA: 0x1732B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerDownEffectPrefab(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIObjectInteractiveEffect)o).pointerDownEffectPrefab =
                (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDownEffectPrefab on a nil value"); }
    }

    // RVA: 0x1732D78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pointerDownActiveObjScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIObjectInteractiveEffect)o).pointerDownActiveObjScale = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pointerDownActiveObjScale on a nil value"); }
    }

    // RVA: 0x1733264
    public UIObjectInteractiveEffectWrap()
    {
    }
}
