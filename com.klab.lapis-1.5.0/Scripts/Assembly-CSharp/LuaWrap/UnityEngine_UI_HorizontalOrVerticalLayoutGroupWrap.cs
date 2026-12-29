// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D0BCA0
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_HorizontalOrVerticalLayoutGroupWrap
{
    // RVA: 0x1D0B87C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(HorizontalOrVerticalLayoutGroup), typeof(LayoutGroup), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("spacing", get_spacing, set_spacing);
        L.RegVar("childForceExpandWidth", get_childForceExpandWidth, set_childForceExpandWidth);
        L.RegVar("childForceExpandHeight", get_childForceExpandHeight, set_childForceExpandHeight);
        L.RegVar("childControlWidth", get_childControlWidth, set_childControlWidth);
        L.RegVar("childControlHeight", get_childControlHeight, set_childControlHeight);
        L.RegVar("childScaleWidth", get_childScaleWidth, set_childScaleWidth);
        L.RegVar("childScaleHeight", get_childScaleHeight, set_childScaleHeight);
        L.EndClass();
    }

    // RVA: 0x1D09CEC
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

    // RVA: 0x1D09F30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_spacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((HorizontalOrVerticalLayoutGroup)o).spacing;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index spacing on a nil value"); }
    }

    // RVA: 0x1D0ABB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_spacing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HorizontalOrVerticalLayoutGroup)o).spacing = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index spacing on a nil value"); }
    }

    // RVA: 0x1D0A100
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childForceExpandWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((HorizontalOrVerticalLayoutGroup)o).childForceExpandWidth;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childForceExpandWidth on a nil value"); }
    }

    // RVA: 0x1D0AD84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_childForceExpandWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HorizontalOrVerticalLayoutGroup)o).childForceExpandWidth = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childForceExpandWidth on a nil value"); }
    }

    // RVA: 0x1D0A2C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childForceExpandHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((HorizontalOrVerticalLayoutGroup)o).childForceExpandHeight;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childForceExpandHeight on a nil value"); }
    }

    // RVA: 0x1D0AF58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_childForceExpandHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HorizontalOrVerticalLayoutGroup)o).childForceExpandHeight = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childForceExpandHeight on a nil value"); }
    }

    // RVA: 0x1D0A490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childControlWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((HorizontalOrVerticalLayoutGroup)o).childControlWidth;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childControlWidth on a nil value"); }
    }

    // RVA: 0x1D0B12C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_childControlWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HorizontalOrVerticalLayoutGroup)o).childControlWidth = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childControlWidth on a nil value"); }
    }

    // RVA: 0x1D0A658
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childControlHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((HorizontalOrVerticalLayoutGroup)o).childControlHeight;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childControlHeight on a nil value"); }
    }

    // RVA: 0x1D0B300
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_childControlHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HorizontalOrVerticalLayoutGroup)o).childControlHeight = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childControlHeight on a nil value"); }
    }

    // RVA: 0x1D0A820
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childScaleWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((HorizontalOrVerticalLayoutGroup)o).childScaleWidth;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childScaleWidth on a nil value"); }
    }

    // RVA: 0x1D0B4D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_childScaleWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HorizontalOrVerticalLayoutGroup)o).childScaleWidth = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childScaleWidth on a nil value"); }
    }

    // RVA: 0x1D0A9E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childScaleHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((HorizontalOrVerticalLayoutGroup)o).childScaleHeight;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childScaleHeight on a nil value"); }
    }

    // RVA: 0x1D0B6A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_childScaleHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((HorizontalOrVerticalLayoutGroup)o).childScaleHeight = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index childScaleHeight on a nil value"); }
    }

}
