// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B33A88
using System;
using LuaInterface;
using UnityEngine.EventSystems;

public class UIScrollViewPageViewWrap
{
    // RVA: 0x1B33644
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollViewPageView), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("PageTo", PageTo);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnScroll", OnScroll);
        L.RegFunction("RefreshPageIndex", RefreshPageIndex);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("smooting", get_smooting, set_smooting);
        L.RegVar("sensitivity", get_sensitivity, set_sensitivity);
        L.RegVar("OnPageChanged", get_OnPageChanged, set_OnPageChanged);
        L.EndClass();
    }

    // RVA: 0x1B31AE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewPageView obj = (UIScrollViewPageView)ToLua.CheckObject<UIScrollViewPageView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnInitializePotentialDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B31D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PageTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewPageView obj = (UIScrollViewPageView)ToLua.CheckObject<UIScrollViewPageView>(L, 1);
            obj.PageTo((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B31EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewPageView obj = (UIScrollViewPageView)ToLua.CheckObject<UIScrollViewPageView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnBeginDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B32118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewPageView obj = (UIScrollViewPageView)ToLua.CheckObject<UIScrollViewPageView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B32348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewPageView obj = (UIScrollViewPageView)ToLua.CheckObject<UIScrollViewPageView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnEndDrag(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B32540
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnScroll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewPageView obj = (UIScrollViewPageView)ToLua.CheckObject<UIScrollViewPageView>(L, 1);
            PointerEventData arg0 = (PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2);
            obj.OnScroll(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B32770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RefreshPageIndex(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UIScrollViewPageView obj = (UIScrollViewPageView)ToLua.CheckObject<UIScrollViewPageView>(L, 1);
            obj.RefreshPageIndex((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B32940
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

    // RVA: 0x1B32B84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_smooting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollViewPageView)o).smooting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index smooting on a nil value"); }
    }

    // RVA: 0x1B32D54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sensitivity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIScrollViewPageView)o).sensitivity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sensitivity on a nil value"); }
    }

    // RVA: 0x1B32F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OnPageChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((UIScrollViewPageView)o).OnPageChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnPageChanged on a nil value"); }
    }

    // RVA: 0x1B330C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_smooting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollViewPageView)o).smooting = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index smooting on a nil value"); }
    }

    // RVA: 0x1B33290
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sensitivity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollViewPageView)o).sensitivity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sensitivity on a nil value"); }
    }

    // RVA: 0x1B3345C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_OnPageChanged(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIScrollViewPageView)o).OnPageChanged = (UIScrollViewPageView.ScrollViewEvent)ToLua.CheckObject<UIScrollViewPageView.ScrollViewEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index OnPageChanged on a nil value"); }
    }
}
