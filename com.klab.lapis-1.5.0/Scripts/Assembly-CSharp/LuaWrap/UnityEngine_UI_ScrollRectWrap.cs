using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnityEngine_UI_ScrollRectWrap
{
    // RVA: 0x21AFE28
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScrollRect), typeof(UIBehaviour), null);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("IsActive", IsActive);
        L.RegFunction("StopMovement", StopMovement);
        L.RegFunction("OnScroll", OnScroll);
        L.RegFunction("OnInitializePotentialDrag", OnInitializePotentialDrag);
        L.RegFunction("OnBeginDrag", OnBeginDrag);
        L.RegFunction("OnEndDrag", OnEndDrag);
        L.RegFunction("OnDrag", OnDrag);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("SetLayoutHorizontal", SetLayoutHorizontal);
        L.RegFunction("SetLayoutVertical", SetLayoutVertical);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("content", get_content, set_content);
        L.RegVar("horizontal", get_horizontal, set_horizontal);
        L.RegVar("vertical", get_vertical, set_vertical);
        L.RegVar("movementType", get_movementType, set_movementType);
        L.RegVar("elasticity", get_elasticity, set_elasticity);
        L.RegVar("inertia", get_inertia, set_inertia);
        L.RegVar("decelerationRate", get_decelerationRate, set_decelerationRate);
        L.RegVar("scrollSensitivity", get_scrollSensitivity, set_scrollSensitivity);
        L.RegVar("viewport", get_viewport, set_viewport);
        L.RegVar("horizontalScrollbar", get_horizontalScrollbar, set_horizontalScrollbar);
        L.RegVar("verticalScrollbar", get_verticalScrollbar, set_verticalScrollbar);
        L.RegVar("horizontalScrollbarVisibility", get_horizontalScrollbarVisibility, set_horizontalScrollbarVisibility);
        L.RegVar("verticalScrollbarVisibility", get_verticalScrollbarVisibility, set_verticalScrollbarVisibility);
        L.RegVar("horizontalScrollbarSpacing", get_horizontalScrollbarSpacing, set_horizontalScrollbarSpacing);
        L.RegVar("verticalScrollbarSpacing", get_verticalScrollbarSpacing, set_verticalScrollbarSpacing);
        L.RegVar("onValueChanged", get_onValueChanged, set_onValueChanged);
        L.RegVar("velocity", get_velocity, set_velocity);
        L.RegVar("normalizedPosition", get_normalizedPosition, set_normalizedPosition);
        L.RegVar("horizontalNormalizedPosition", get_horizontalNormalizedPosition, set_horizontalNormalizedPosition);
        L.RegVar("verticalNormalizedPosition", get_verticalNormalizedPosition, set_verticalNormalizedPosition);
        L.RegVar("minWidth", get_minWidth, null);
        L.RegVar("preferredWidth", get_preferredWidth, null);
        L.RegVar("flexibleWidth", get_flexibleWidth, null);
        L.RegVar("minHeight", get_minHeight, null);
        L.RegVar("preferredHeight", get_preferredHeight, null);
        L.RegVar("flexibleHeight", get_flexibleHeight, null);
        L.RegVar("layoutPriority", get_layoutPriority, null);
        L.EndClass();
    }

    // RVA: 0x21A897C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.Rebuild((CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A8BD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A8D8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A8F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            LuaDLL.lua_pushboolean(L, target.IsActive());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A9134
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopMovement(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.StopMovement();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A92EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnScroll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.OnScroll((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A951C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnInitializePotentialDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.OnInitializePotentialDrag((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A974C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeginDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.OnBeginDrag((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A997C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEndDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.OnEndDrag((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A9BAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDrag(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.OnDrag((PointerEventData)ToLua.CheckObject<PointerEventData>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A9DDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A9F94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21AA14C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.SetLayoutHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21AA304
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScrollRect target = (ScrollRect)ToLua.CheckObject<ScrollRect>(L, 1);
            target.SetLayoutVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21AA4BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21AA700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_content(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ScrollRect)obj).content);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index content on a nil value"); }
    }

    // RVA: 0x21AA8A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontal(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ScrollRect)obj).horizontal);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontal on a nil value"); }
    }

    // RVA: 0x21AAA70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vertical(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ScrollRect)obj).vertical);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index vertical on a nil value"); }
    }

    // RVA: 0x21AAC38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_movementType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScrollRect)obj).movementType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index movementType on a nil value"); }
    }

    // RVA: 0x21AADF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_elasticity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).elasticity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index elasticity on a nil value"); }
    }

    // RVA: 0x21AAFC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inertia(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ScrollRect)obj).inertia);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inertia on a nil value"); }
    }

    // RVA: 0x21AB18C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_decelerationRate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).decelerationRate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index decelerationRate on a nil value"); }
    }

    // RVA: 0x21AB35C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scrollSensitivity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).scrollSensitivity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scrollSensitivity on a nil value"); }
    }

    // RVA: 0x21AB52C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_viewport(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ScrollRect)obj).viewport);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index viewport on a nil value"); }
    }

    // RVA: 0x21AB6D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalScrollbar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScrollRect)obj).horizontalScrollbar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalScrollbar on a nil value"); }
    }

    // RVA: 0x21AB874
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalScrollbar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScrollRect)obj).verticalScrollbar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalScrollbar on a nil value"); }
    }

    // RVA: 0x21ABA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalScrollbarVisibility(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScrollRect)obj).horizontalScrollbarVisibility);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x21ABBD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalScrollbarVisibility(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScrollRect)obj).verticalScrollbarVisibility);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x21ABD8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalScrollbarSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).horizontalScrollbarSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x21ABF5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalScrollbarSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).verticalScrollbarSpacing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x21AC12C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onValueChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScrollRect)obj).onValueChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x21AC2CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScrollRect)obj).velocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x21AC46C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_normalizedPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScrollRect)obj).normalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index normalizedPosition on a nil value"); }
    }

    // RVA: 0x21AC618
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_horizontalNormalizedPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).horizontalNormalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x21AC7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_verticalNormalizedPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).verticalNormalizedPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x21AC9D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).minWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minWidth on a nil value"); }
    }

    // RVA: 0x21ACBEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).preferredWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index preferredWidth on a nil value"); }
    }

    // RVA: 0x21ACE00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).flexibleWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flexibleWidth on a nil value"); }
    }

    // RVA: 0x21AD014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).minHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index minHeight on a nil value"); }
    }

    // RVA: 0x21AD228
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).preferredHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index preferredHeight on a nil value"); }
    }

    // RVA: 0x21AD43C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ScrollRect)obj).flexibleHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index flexibleHeight on a nil value"); }
    }

    // RVA: 0x21AD650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layoutPriority(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ScrollRect)obj).layoutPriority);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layoutPriority on a nil value"); }
    }

    // RVA: 0x21AD858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_content(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).content = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index content on a nil value"); }
    }

    // RVA: 0x21ADA60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontal(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).horizontal = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontal on a nil value"); }
    }

    // RVA: 0x21ADC2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_vertical(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).vertical = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index vertical on a nil value"); }
    }

    // RVA: 0x21ADDF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_movementType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).movementType = (ScrollRect.MovementType)ToLua.CheckObject(L, 2, typeof(ScrollRect.MovementType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index movementType on a nil value"); }
    }

    // RVA: 0x21AE014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_elasticity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).elasticity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index elasticity on a nil value"); }
    }

    // RVA: 0x21AE1E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inertia(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).inertia = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inertia on a nil value"); }
    }

    // RVA: 0x21AE3AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_decelerationRate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).decelerationRate = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index decelerationRate on a nil value"); }
    }

    // RVA: 0x21AE578
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scrollSensitivity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).scrollSensitivity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scrollSensitivity on a nil value"); }
    }

    // RVA: 0x21AE744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_viewport(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).viewport = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index viewport on a nil value"); }
    }

    // RVA: 0x21AE960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalScrollbar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).horizontalScrollbar = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalScrollbar on a nil value"); }
    }

    // RVA: 0x21AEB5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalScrollbar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).verticalScrollbar = (Scrollbar)ToLua.CheckObject<Scrollbar>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalScrollbar on a nil value"); }
    }

    // RVA: 0x21AED58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalScrollbarVisibility(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).horizontalScrollbarVisibility = (ScrollRect.ScrollbarVisibility)ToLua.CheckObject(L, 2, typeof(ScrollRect.ScrollbarVisibility));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x21AEF7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalScrollbarVisibility(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).verticalScrollbarVisibility = (ScrollRect.ScrollbarVisibility)ToLua.CheckObject(L, 2, typeof(ScrollRect.ScrollbarVisibility));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalScrollbarVisibility on a nil value"); }
    }

    // RVA: 0x21AF1A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalScrollbarSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).horizontalScrollbarSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x21AF374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalScrollbarSpacing(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).verticalScrollbarSpacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalScrollbarSpacing on a nil value"); }
    }

    // RVA: 0x21AF548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onValueChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).onValueChanged = (ScrollRect.ScrollRectEvent)ToLua.CheckObject<ScrollRect.ScrollRectEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onValueChanged on a nil value"); }
    }

    // RVA: 0x21AF730
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_velocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).velocity = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x21AF8D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_normalizedPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).normalizedPosition = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index normalizedPosition on a nil value"); }
    }

    // RVA: 0x21AFA80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_horizontalNormalizedPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).horizontalNormalizedPosition = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index horizontalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x21AFC54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_verticalNormalizedPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ScrollRect)obj).verticalNormalizedPosition = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index verticalNormalizedPosition on a nil value"); }
    }

    // RVA: 0x21B0CF0
    public UnityEngine_UI_ScrollRectWrap() { }
}
