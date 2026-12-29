// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24C7A68
using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UnityEngine_UI_ToggleGroupWrap
{
    // RVA: 0x24C76F4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ToggleGroup), typeof(UIBehaviour), null);
        L.RegFunction("NotifyToggleOn", NotifyToggleOn);
        L.RegFunction("UnregisterToggle", UnregisterToggle);
        L.RegFunction("RegisterToggle", RegisterToggle);
        L.RegFunction("EnsureValidState", EnsureValidState);
        L.RegFunction("AnyTogglesOn", AnyTogglesOn);
        L.RegFunction("ActiveToggles", ActiveToggles);
        L.RegFunction("SetAllTogglesOff", SetAllTogglesOff);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("allowSwitchOff", get_allowSwitchOff, set_allowSwitchOff);
        L.EndClass();
    }

    // RVA: 0x24C61D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int NotifyToggleOn(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 3)
            {
                ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
                Toggle arg0 = (Toggle)ToLua.CheckObject<Toggle>(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                obj.NotifyToggleOn(arg0, arg1);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
                Toggle arg0 = (Toggle)ToLua.CheckObject<Toggle>(L, 2);
                obj.NotifyToggleOn(arg0);
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.UI.ToggleGroup.NotifyToggleOn");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C656C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnregisterToggle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
            Toggle arg0 = (Toggle)ToLua.CheckObject<Toggle>(L, 2);
            obj.UnregisterToggle(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C6768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegisterToggle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
            Toggle arg0 = (Toggle)ToLua.CheckObject<Toggle>(L, 2);
            obj.RegisterToggle(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C6964
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnsureValidState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
            obj.EnsureValidState();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C6AEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AnyTogglesOn(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
            bool ret = obj.AnyTogglesOn();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C6CB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ActiveToggles(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
            IEnumerable<Toggle> ret = obj.ActiveToggles();
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C6E50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAllTogglesOff(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
                bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
                obj.SetAllTogglesOff(arg0);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                ToggleGroup obj = (ToggleGroup)ToLua.CheckObject<ToggleGroup>(L, 1);
                obj.SetAllTogglesOff();
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.UI.ToggleGroup.SetAllTogglesOff");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24C711C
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

    // RVA: 0x24C7360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowSwitchOff(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((ToggleGroup)o).allowSwitchOff;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index allowSwitchOff on a nil value"); }
    }

    // RVA: 0x24C7528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowSwitchOff(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ToggleGroup)o).allowSwitchOff = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index allowSwitchOff on a nil value"); }
    }

}
