// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B3105C
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIScrollViewContentWrap
{
    // RVA: 0x1B30D68
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollViewContent), typeof(UIBehaviour), null);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnScroll", OnScroll);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("scrollView", get_scrollView, set_scrollView);
        L.EndClass();
    }

    // RVA: 0x1B2FCAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewContent obj = (UIScrollViewContent)ToLua.CheckObject<UIScrollViewContent>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnInitializePotentialDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B2FEDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewContent obj = (UIScrollViewContent)ToLua.CheckObject<UIScrollViewContent>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3010C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewContent obj = (UIScrollViewContent)ToLua.CheckObject<UIScrollViewContent>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3033C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewContent obj = (UIScrollViewContent)ToLua.CheckObject<UIScrollViewContent>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3056C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnScroll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewContent obj = (UIScrollViewContent)ToLua.CheckObject<UIScrollViewContent>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnScroll(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B3079C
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

    // RVA: 0x1B309E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scrollView(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            UIScrollView ret = ((UIScrollViewContent)o).scrollView;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollView on a nil value"); }
    }

    // RVA: 0x1B30B80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scrollView(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollViewContent)o).scrollView =
                (UIScrollView)ToLua.CheckObject<UIScrollView>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scrollView on a nil value"); }
    }

    // RVA: 0x1B3105C
    public UIScrollViewContentWrap()
    {
    }
}
