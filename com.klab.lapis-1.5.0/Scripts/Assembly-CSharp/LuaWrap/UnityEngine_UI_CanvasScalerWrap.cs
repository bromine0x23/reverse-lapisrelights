// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1CFB4D0
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnityEngine_UI_CanvasScalerWrap
{
    // RVA: 0x1CFAF74
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CanvasScaler), typeof(UIBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("uiScaleMode", get_uiScaleMode, set_uiScaleMode);
        L.RegVar("referencePixelsPerUnit", get_referencePixelsPerUnit, set_referencePixelsPerUnit);
        L.RegVar("scaleFactor", get_scaleFactor, set_scaleFactor);
        L.RegVar("referenceResolution", get_referenceResolution, set_referenceResolution);
        L.RegVar("screenMatchMode", get_screenMatchMode, set_screenMatchMode);
        L.RegVar("matchWidthOrHeight", get_matchWidthOrHeight, set_matchWidthOrHeight);
        L.RegVar("physicalUnit", get_physicalUnit, set_physicalUnit);
        L.RegVar("fallbackScreenDPI", get_fallbackScreenDPI, set_fallbackScreenDPI);
        L.RegVar("defaultSpriteDPI", get_defaultSpriteDPI, set_defaultSpriteDPI);
        L.RegVar("dynamicPixelsPerUnit", get_dynamicPixelsPerUnit, set_dynamicPixelsPerUnit);
        L.EndClass();
    }

    // RVA: 0x1CF88A4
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

    // RVA: 0x1CF8AE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_uiScaleMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CanvasScaler.ScaleMode ret = ((CanvasScaler)o).uiScaleMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index uiScaleMode on a nil value"); }
    }

    // RVA: 0x1CF9C9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_uiScaleMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).uiScaleMode = (CanvasScaler.ScaleMode)ToLua.CheckObject(L, 2, typeof(CanvasScaler.ScaleMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index uiScaleMode on a nil value"); }
    }

    // RVA: 0x1CF8CA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_referencePixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CanvasScaler)o).referencePixelsPerUnit;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index referencePixelsPerUnit on a nil value"); }
    }

    // RVA: 0x1CF9EB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_referencePixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).referencePixelsPerUnit = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index referencePixelsPerUnit on a nil value"); }
    }

    // RVA: 0x1CF8E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scaleFactor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CanvasScaler)o).scaleFactor;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleFactor on a nil value"); }
    }

    // RVA: 0x1CFA084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scaleFactor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).scaleFactor = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index scaleFactor on a nil value"); }
    }

    // RVA: 0x1CF9044
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_referenceResolution(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((CanvasScaler)o).referenceResolution;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index referenceResolution on a nil value"); }
    }

    // RVA: 0x1CFA258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_referenceResolution(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).referenceResolution = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index referenceResolution on a nil value"); }
    }

    // RVA: 0x1CF91E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_screenMatchMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CanvasScaler.ScreenMatchMode ret = ((CanvasScaler)o).screenMatchMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index screenMatchMode on a nil value"); }
    }

    // RVA: 0x1CFA404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_screenMatchMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).screenMatchMode = (CanvasScaler.ScreenMatchMode)ToLua.CheckObject(L, 2, typeof(CanvasScaler.ScreenMatchMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index screenMatchMode on a nil value"); }
    }

    // RVA: 0x1CF93A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_matchWidthOrHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CanvasScaler)o).matchWidthOrHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index matchWidthOrHeight on a nil value"); }
    }

    // RVA: 0x1CFA620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_matchWidthOrHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).matchWidthOrHeight = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index matchWidthOrHeight on a nil value"); }
    }

    // RVA: 0x1CF9570
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_physicalUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CanvasScaler.Unit ret = ((CanvasScaler)o).physicalUnit;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index physicalUnit on a nil value"); }
    }

    // RVA: 0x1CFA7EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_physicalUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).physicalUnit = (CanvasScaler.Unit)ToLua.CheckObject(L, 2, typeof(CanvasScaler.Unit));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index physicalUnit on a nil value"); }
    }

    // RVA: 0x1CF972C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fallbackScreenDPI(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CanvasScaler)o).fallbackScreenDPI;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fallbackScreenDPI on a nil value"); }
    }

    // RVA: 0x1CFAA08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fallbackScreenDPI(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).fallbackScreenDPI = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fallbackScreenDPI on a nil value"); }
    }

    // RVA: 0x1CF98FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultSpriteDPI(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CanvasScaler)o).defaultSpriteDPI;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index defaultSpriteDPI on a nil value"); }
    }

    // RVA: 0x1CFABD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultSpriteDPI(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).defaultSpriteDPI = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index defaultSpriteDPI on a nil value"); }
    }

    // RVA: 0x1CF9ACC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dynamicPixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CanvasScaler)o).dynamicPixelsPerUnit;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dynamicPixelsPerUnit on a nil value"); }
    }

    // RVA: 0x1CFADA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_dynamicPixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CanvasScaler)o).dynamicPixelsPerUnit = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dynamicPixelsPerUnit on a nil value"); }
    }

}
