using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class UILoopScrollViewWrap
{
    // RVA: 0x172E2F8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UILoopScrollView), typeof(MonoBehaviour), null);
        L.RegFunction("OnGotoNext", OnGotoNext);
        L.RegFunction("OnGotoPrevious", OnGotoPrevious);
        L.RegFunction("OnBeginDragView", OnBeginDragView);
        L.RegFunction("OnDragView", OnDragView);
        L.RegFunction("OnDragViewEnd", OnDragViewEnd);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onTweenComplete", get_onTweenComplete, set_onTweenComplete);
        L.RegVar("onChangeItem", get_onChangeItem, set_onChangeItem);
        L.RegVar("centerScale", get_centerScale, set_centerScale);
        L.RegVar("xSpace", get_xSpace, set_xSpace);
        L.RegVar("cellWidth", get_cellWidth, set_cellWidth);
        L.RegVar("yFixedPositionValue", get_yFixedPositionValue, set_yFixedPositionValue);
        L.RegVar("startCenterIndex", get_startCenterIndex, set_startCenterIndex);
        L.RegVar("lerpDuration", get_lerpDuration, set_lerpDuration);
        L.RegVar("factor", get_factor, set_factor);
        L.RegVar("listItems", get_listItems, set_listItems);
        L.RegVar("EnableDrag", get_EnableDrag, set_EnableDrag);
        L.EndClass();
    }

    // RVA: 0x172B18C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnGotoNext(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UILoopScrollView)ToLua.CheckObject<UILoopScrollView>(L, 1);
            obj.OnGotoNext();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172B310
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnGotoPrevious(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UILoopScrollView)ToLua.CheckObject<UILoopScrollView>(L, 1);
            obj.OnGotoPrevious();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172B494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDragView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UILoopScrollView)ToLua.CheckObject<UILoopScrollView>(L, 1);
            obj.OnBeginDragView();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172B618
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDragView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (UILoopScrollView)ToLua.CheckObject<UILoopScrollView>(L, 1);
            obj.OnDragView(ToLua.ToVector2(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172B7C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDragViewEnd(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (UILoopScrollView)ToLua.CheckObject<UILoopScrollView>(L, 1);
            obj.OnDragViewEnd();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172B944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x172BB88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onTweenComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UILoopScrollView)o).onTweenComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onTweenComplete on a nil value"); }
    }

    // RVA: 0x172BD28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onChangeItem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UILoopScrollView)o).onChangeItem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChangeItem on a nil value"); }
    }

    // RVA: 0x172BEC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_centerScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UILoopScrollView)o).centerScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index centerScale on a nil value"); }
    }

    // RVA: 0x172C098
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_xSpace(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UILoopScrollView)o).xSpace);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index xSpace on a nil value"); }
    }

    // RVA: 0x172C268
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cellWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UILoopScrollView)o).cellWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cellWidth on a nil value"); }
    }

    // RVA: 0x172C438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_yFixedPositionValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UILoopScrollView)o).yFixedPositionValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index yFixedPositionValue on a nil value"); }
    }

    // RVA: 0x172C608
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startCenterIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UILoopScrollView)o).startCenterIndex);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startCenterIndex on a nil value"); }
    }

    // RVA: 0x172C7CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lerpDuration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UILoopScrollView)o).lerpDuration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index lerpDuration on a nil value"); }
    }

    // RVA: 0x172C99C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_factor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UILoopScrollView)o).factor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index factor on a nil value"); }
    }

    // RVA: 0x172CB6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_listItems(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UILoopScrollView)o).listItems);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index listItems on a nil value"); }
    }

    // RVA: 0x172CD14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EnableDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UILoopScrollView)o).EnableDrag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EnableDrag on a nil value"); }
    }

    // RVA: 0x172CEDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onTweenComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).onTweenComplete = (UnityAction<UILoopScrollViewItem>)ToLua.CheckDelegate<UnityAction<UILoopScrollViewItem>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onTweenComplete on a nil value"); }
    }

    // RVA: 0x172D0A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onChangeItem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).onChangeItem = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onChangeItem on a nil value"); }
    }

    // RVA: 0x172D274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_centerScale(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).centerScale = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index centerScale on a nil value"); }
    }

    // RVA: 0x172D440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_xSpace(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).xSpace = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index xSpace on a nil value"); }
    }

    // RVA: 0x172D60C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cellWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).cellWidth = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cellWidth on a nil value"); }
    }

    // RVA: 0x172D7D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_yFixedPositionValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).yFixedPositionValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index yFixedPositionValue on a nil value"); }
    }

    // RVA: 0x172D9A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startCenterIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).startCenterIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startCenterIndex on a nil value"); }
    }

    // RVA: 0x172DB70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lerpDuration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).lerpDuration = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index lerpDuration on a nil value"); }
    }

    // RVA: 0x172DD3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_factor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).factor = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index factor on a nil value"); }
    }

    // RVA: 0x172DF08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_listItems(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).listItems = (List<UILoopScrollViewItem>)ToLua.CheckObject(L, 2, typeof(List<UILoopScrollViewItem>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index listItems on a nil value"); }
    }

    // RVA: 0x172E12C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_EnableDrag(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UILoopScrollView)o).EnableDrag = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EnableDrag on a nil value"); }
    }

    // RVA: 0x172E9FC
    public UILoopScrollViewWrap() { }
}
