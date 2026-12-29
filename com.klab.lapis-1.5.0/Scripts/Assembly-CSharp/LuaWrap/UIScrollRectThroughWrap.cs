// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1738154
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIScrollRectThroughWrap
{
    // RVA: 0x1737EC8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollRectThrough), typeof(ScrollRect), null);
        L.RegFunction("SetEventParent", SetEventParent);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnScroll", OnScroll);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x17371BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEventParent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollRectThrough obj = (UIScrollRectThrough)ToLua.CheckObject<UIScrollRectThrough>(L, 1);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.SetEventParent(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17373C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollRectThrough obj = (UIScrollRectThrough)ToLua.CheckObject<UIScrollRectThrough>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17375F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollRectThrough obj = (UIScrollRectThrough)ToLua.CheckObject<UIScrollRectThrough>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1737824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollRectThrough obj = (UIScrollRectThrough)ToLua.CheckObject<UIScrollRectThrough>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1737A54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnScroll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollRectThrough obj = (UIScrollRectThrough)ToLua.CheckObject<UIScrollRectThrough>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnScroll(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1737C84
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

    // RVA: 0x1738154
    public UIScrollRectThroughWrap()
    {
    }
}
