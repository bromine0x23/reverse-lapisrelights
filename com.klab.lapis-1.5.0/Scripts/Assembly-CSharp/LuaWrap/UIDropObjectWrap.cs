// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19DDD98
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIDropObjectWrap
{
    // RVA: 0x19DDA64
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIDropObject), typeof(MonoBehaviour), null);
        L.RegFunction("OnPointerEnter", OnPointerEnter);
        L.RegFunction("OnDrop", OnDrop);
        L.RegFunction("OnPointerExit", OnPointerExit);
        L.RegFunction("SetDropCallback", SetDropCallback);
        L.RegFunction("SetDropCallbackWithNoColor", SetDropCallbackWithNoColor);
        L.RegFunction("SetEnterAndLeaveCallback", SetEnterAndLeaveCallback);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("CanDrop", get_CanDrop, set_CanDrop);
        L.EndClass();
    }

    // RVA: 0x19DC8FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerEnter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDropObject obj = (UIDropObject)ToLua.CheckObject<UIDropObject>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerEnter(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DCAF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDropObject obj = (UIDropObject)ToLua.CheckObject<UIDropObject>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrop(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DCCEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPointerExit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDropObject obj = (UIDropObject)ToLua.CheckObject<UIDropObject>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnPointerExit(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DCEE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDropCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDropObject obj = (UIDropObject)ToLua.CheckObject<UIDropObject>(L, 1);
            Action<GameObject, GameObject> arg0 =
                (Action<GameObject, GameObject>)ToLua.CheckDelegate<Action<GameObject, GameObject>>(L, 2);
            obj.SetDropCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DD0B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDropCallbackWithNoColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIDropObject obj = (UIDropObject)ToLua.CheckObject<UIDropObject>(L, 1);
            Action<GameObject, GameObject> arg0 =
                (Action<GameObject, GameObject>)ToLua.CheckDelegate<Action<GameObject, GameObject>>(L, 2);
            obj.SetDropCallbackWithNoColor(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DD280
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEnterAndLeaveCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UIDropObject obj = (UIDropObject)ToLua.CheckObject<UIDropObject>(L, 1);
            Action<GameObject> arg0 = (Action<GameObject>)ToLua.CheckDelegate<Action<GameObject>>(L, 2);
            Action<GameObject> arg1 = (Action<GameObject>)ToLua.CheckDelegate<Action<GameObject>>(L, 3);
            obj.SetEnterAndLeaveCallback(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DD48C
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

    // RVA: 0x19DD6D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CanDrop(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIDropObject)o).CanDrop);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrop on a nil value"); }
    }

    // RVA: 0x19DD898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_CanDrop(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIDropObject)o).CanDrop = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CanDrop on a nil value"); }
    }

    // RVA: 0x19DDD98
    public UIDropObjectWrap()
    {
    }
}
