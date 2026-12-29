// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIScrollView_ScrollViewEventWrap / UIScrollView_ScrollViewChangedEventWrap
//  来源：dump_model.json + IDA ARM64
//        ScrollViewEventWrap:        0x1DF27EC / 0x1DF2634 / 0x1DF2938
//        ScrollViewChangedEventWrap: 0x1DF24E0 / 0x1DF2328 / 0x1DF262C
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine.Events;

public class UIScrollView_ScrollViewEventWrap
{
    // RVA: 0x1DF27EC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollView.ScrollViewEvent), typeof(UnityEvent<UnityEngine.Vector2>), null);
        L.RegFunction("New", _CreateUIScrollView_ScrollViewEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1DF2634
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUIScrollView_ScrollViewEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UIScrollView.ScrollViewEvent.New");
                return 0;
            }

            UIScrollView.ScrollViewEvent obj = new UIScrollView.ScrollViewEvent();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1DF2938
    public UIScrollView_ScrollViewEventWrap() { }
}

public class UIScrollView_ScrollViewChangedEventWrap
{
    // RVA: 0x1DF24E0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollView.ScrollViewChangedEvent),
            typeof(UnityEvent<List<int>, bool>), null);
        L.RegFunction("New", _CreateUIScrollView_ScrollViewChangedEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1DF2328
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUIScrollView_ScrollViewChangedEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UIScrollView.ScrollViewChangedEvent.New");
                return 0;
            }

            UIScrollView.ScrollViewChangedEvent obj = new UIScrollView.ScrollViewChangedEvent();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1DF262C
    public UIScrollView_ScrollViewChangedEventWrap() { }
}

public class UIScrollViewPageView_ScrollViewEventWrap
{
    // RVA: 0x1B33C44
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollViewPageView.ScrollViewEvent), typeof(UnityEvent<int>), null);
        L.RegFunction("New", _CreateUIScrollViewPageView_ScrollViewEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1B33A90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUIScrollViewPageView_ScrollViewEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UIScrollViewPageView.ScrollViewEvent.New");
                return 0;
            }

            UIScrollViewPageView.ScrollViewEvent obj = new UIScrollViewPageView.ScrollViewEvent();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B33D90
    public UIScrollViewPageView_ScrollViewEventWrap() { }
}

public class UIScrollTest_ScrollChangeEventWrap
{
    // RVA: 0x1B28DE0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIScrollTest.ScrollChangeEvent), typeof(UnityEvent<bool>), null);
        L.RegFunction("New", _CreateUIScrollTest_ScrollChangeEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1B28C2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUIScrollTest_ScrollChangeEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UIScrollTest.ScrollChangeEvent.New");
                return 0;
            }

            UIScrollTest.ScrollChangeEvent obj = new UIScrollTest.ScrollChangeEvent();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B28F2C
    public UIScrollTest_ScrollChangeEventWrap() { }
}
