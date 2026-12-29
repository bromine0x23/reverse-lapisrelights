// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D5F1B0
using System;
using LuaInterface;
using UnityEngine;

public class SpineAspectRatioFitterWrap
{
    // RVA: 0x1D5EEC4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SpineAspectRatioFitter), typeof(MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("designWidth", get_designWidth, set_designWidth);
        L.RegVar("designHeight", get_designHeight, set_designHeight);
        L.RegVar("aspectMode", get_aspectMode, set_aspectMode);
        L.RegVar("aspectRatio", get_aspectRatio, set_aspectRatio);
        L.EndClass();
    }

    // RVA: 0x1D5DDD4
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

    // RVA: 0x1D5E018
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_designWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((SpineAspectRatioFitter)o).designWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index designWidth on a nil value"); }
    }

    // RVA: 0x1D5E1E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_designHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((SpineAspectRatioFitter)o).designHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index designHeight on a nil value"); }
    }

    // RVA: 0x1D5E3B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_aspectMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            SpineAspectRatioFitter.AspectMode ret = ((SpineAspectRatioFitter)o).aspectMode;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index aspectMode on a nil value"); }
    }

    // RVA: 0x1D5E574
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_aspectRatio(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((SpineAspectRatioFitter)o).aspectRatio;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index aspectRatio on a nil value"); }
    }

    // RVA: 0x1D5E744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_designWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpineAspectRatioFitter)o).designWidth = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index designWidth on a nil value"); }
    }

    // RVA: 0x1D5E910
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_designHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpineAspectRatioFitter)o).designHeight = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index designHeight on a nil value"); }
    }

    // RVA: 0x1D5EADC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_aspectMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpineAspectRatioFitter)o).aspectMode =
                (SpineAspectRatioFitter.AspectMode)ToLua.CheckObject(L, 2,
                    typeof(SpineAspectRatioFitter.AspectMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index aspectMode on a nil value"); }
    }

    // RVA: 0x1D5ECF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_aspectRatio(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SpineAspectRatioFitter)o).aspectRatio = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index aspectRatio on a nil value"); }
    }

    // RVA: 0x1D5F1B0
    public SpineAspectRatioFitterWrap()
    {
    }
}
