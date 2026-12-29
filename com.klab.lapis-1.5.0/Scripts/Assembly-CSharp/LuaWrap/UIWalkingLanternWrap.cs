// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x189C9F4
using System;
using LuaInterface;
using UnityEngine;

public class UIWalkingLanternWrap
{
    // RVA: 0x189C770
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIWalkingLantern), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("child", get_child, set_child);
        L.RegVar("offset", get_offset, set_offset);
        L.RegVar("speed", get_speed, set_speed);
        L.EndClass();
    }

    // RVA: 0x189BA44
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

    // RVA: 0x189BC88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_child(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIWalkingLantern)o).child);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index child on a nil value"); }
    }

    // RVA: 0x189BE30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_offset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIWalkingLantern)o).offset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offset on a nil value"); }
    }

    // RVA: 0x189C000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_speed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIWalkingLantern)o).speed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index speed on a nil value"); }
    }

    // RVA: 0x189C1D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_child(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIWalkingLantern)o).child = (RectTransform)ToLua.CheckObject(L, 2, typeof(RectTransform));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index child on a nil value"); }
    }

    // RVA: 0x189C3D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_offset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIWalkingLantern)o).offset = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index offset on a nil value"); }
    }

    // RVA: 0x189C5A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_speed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIWalkingLantern)o).speed = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index speed on a nil value"); }
    }
}
