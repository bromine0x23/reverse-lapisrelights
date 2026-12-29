// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21A3C4C
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnityEngine_UI_LayoutGroupWrap
{
    // RVA: 0x21A3754
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEngine.UI.LayoutGroup), typeof(UIBehaviour), null);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("SetLayoutHorizontal", SetLayoutHorizontal);
        L.RegFunction("SetLayoutVertical", SetLayoutVertical);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("padding", get_padding, set_padding);
        L.RegVar("childAlignment", get_childAlignment, set_childAlignment);
        L.RegVar("minWidth", get_minWidth, null);
        L.RegVar("preferredWidth", get_preferredWidth, null);
        L.RegVar("flexibleWidth", get_flexibleWidth, null);
        L.RegVar("minHeight", get_minHeight, null);
        L.RegVar("preferredHeight", get_preferredHeight, null);
        L.RegVar("flexibleHeight", get_flexibleHeight, null);
        L.RegVar("layoutPriority", get_layoutPriority, null);
        L.EndClass();
    }

    // RVA: 0x21A1834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEngine.UI.LayoutGroup obj = (UnityEngine.UI.LayoutGroup)ToLua.CheckObject<UnityEngine.UI.LayoutGroup>(L, 1);
            obj.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A19EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEngine.UI.LayoutGroup obj = (UnityEngine.UI.LayoutGroup)ToLua.CheckObject<UnityEngine.UI.LayoutGroup>(L, 1);
            obj.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A1BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEngine.UI.LayoutGroup obj = (UnityEngine.UI.LayoutGroup)ToLua.CheckObject<UnityEngine.UI.LayoutGroup>(L, 1);
            obj.SetLayoutHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A1D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayoutVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEngine.UI.LayoutGroup obj = (UnityEngine.UI.LayoutGroup)ToLua.CheckObject<UnityEngine.UI.LayoutGroup>(L, 1);
            obj.SetLayoutVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A1F14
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

    // RVA: 0x21A2158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_padding(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RectOffset ret = ((UnityEngine.UI.LayoutGroup)o).padding;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index padding on a nil value"); }
    }

    // RVA: 0x21A22F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childAlignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            TextAnchor ret = ((UnityEngine.UI.LayoutGroup)o).childAlignment;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childAlignment on a nil value"); }
    }

    // RVA: 0x21A24B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((UnityEngine.UI.LayoutGroup)o).minWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minWidth on a nil value"); }
    }

    // RVA: 0x21A26C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((UnityEngine.UI.LayoutGroup)o).preferredWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredWidth on a nil value"); }
    }

    // RVA: 0x21A28DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((UnityEngine.UI.LayoutGroup)o).flexibleWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flexibleWidth on a nil value"); }
    }

    // RVA: 0x21A2AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((UnityEngine.UI.LayoutGroup)o).minHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minHeight on a nil value"); }
    }

    // RVA: 0x21A2D04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((UnityEngine.UI.LayoutGroup)o).preferredHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredHeight on a nil value"); }
    }

    // RVA: 0x21A2F18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((UnityEngine.UI.LayoutGroup)o).flexibleHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flexibleHeight on a nil value"); }
    }

    // RVA: 0x21A312C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layoutPriority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((UnityEngine.UI.LayoutGroup)o).layoutPriority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index layoutPriority on a nil value"); }
    }

    // RVA: 0x21A3334
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_padding(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UnityEngine.UI.LayoutGroup)o).padding = (RectOffset)ToLua.CheckObject<RectOffset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index padding on a nil value"); }
    }

    // RVA: 0x21A3530
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_childAlignment(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UnityEngine.UI.LayoutGroup)o).childAlignment = (TextAnchor)ToLua.CheckObject(L, 2, typeof(TextAnchor));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childAlignment on a nil value"); }
    }

}
