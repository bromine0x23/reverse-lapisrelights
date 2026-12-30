using System;
using System.Collections.Generic;
using LuaInterface;
using SeanLib.PostProcessV2;

public class EffectSettingWrap
{
    // RVA: 0x174A1B0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EffectSetting), typeof(object), null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("expend", get_expend, set_expend);
        L.RegVar("enable", get_enable, set_enable);
        L.RegVar("debugShow", get_debugShow, set_debugShow);
        L.RegVar("Expend", get_Expend, set_Expend);
        L.RegVar("Changed", get_Changed, set_Changed);
        L.RegVar("Enable", get_Enable, set_Enable);
        L.RegVar("DebugShow", get_DebugShow, set_DebugShow);
        L.RegVar("EffectName", get_EffectName, null);
        L.RegVar("DebugStepCount", get_DebugStepCount, null);
        L.RegVar("Available", get_Available, null);
        L.EndClass();
    }

    // RVA: 0x174829C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_expend(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((EffectSetting)o).expend);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index expend on a nil value"); }
    }

    // RVA: 0x1748464
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((EffectSetting)o).enable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enable on a nil value"); }
    }

    // RVA: 0x174862C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_debugShow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((EffectSetting)o).debugShow);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index debugShow on a nil value"); }
    }

    // RVA: 0x17487F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Expend(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((EffectSetting)o).Expend);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Expend on a nil value"); }
    }

    // RVA: 0x17489B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Changed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((EffectSetting)o).Changed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Changed on a nil value"); }
    }

    // RVA: 0x1748B80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Enable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((EffectSetting)o).Enable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Enable on a nil value"); }
    }

    // RVA: 0x1748D48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DebugShow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((EffectSetting)o).DebugShow);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DebugShow on a nil value"); }
    }

    // RVA: 0x1748F0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EffectName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((EffectSetting)o).EffectName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EffectName on a nil value"); }
    }

    // RVA: 0x1749114
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DebugStepCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((EffectSetting)o).DebugStepCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DebugStepCount on a nil value"); }
    }

    // RVA: 0x174931C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Available(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((EffectSetting)o).Available);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Available on a nil value"); }
    }

    // RVA: 0x174951C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_expend(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = LuaDLL.luaL_checkboolean(L, 2);
            ((EffectSetting)o).expend = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index expend on a nil value"); }
    }

    // RVA: 0x17496E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = LuaDLL.luaL_checkboolean(L, 2);
            ((EffectSetting)o).enable = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enable on a nil value"); }
    }

    // RVA: 0x17498B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_debugShow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (int)LuaDLL.luaL_checknumber(L, 2);
            ((EffectSetting)o).debugShow = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index debugShow on a nil value"); }
    }

    // RVA: 0x1749A80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Expend(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = LuaDLL.luaL_checkboolean(L, 2);
            ((EffectSetting)o).Expend = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Expend on a nil value"); }
    }

    // RVA: 0x1749C4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Changed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = LuaDLL.luaL_checkboolean(L, 2);
            ((EffectSetting)o).Changed = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Changed on a nil value"); }
    }

    // RVA: 0x1749E18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Enable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = LuaDLL.luaL_checkboolean(L, 2);
            ((EffectSetting)o).Enable = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Enable on a nil value"); }
    }

    // RVA: 0x1749FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DebugShow(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var value = (int)LuaDLL.luaL_checknumber(L, 2);
            ((EffectSetting)o).DebugShow = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DebugShow on a nil value"); }
    }

    // RVA: 0x174A660
    public EffectSettingWrap() { }
}
