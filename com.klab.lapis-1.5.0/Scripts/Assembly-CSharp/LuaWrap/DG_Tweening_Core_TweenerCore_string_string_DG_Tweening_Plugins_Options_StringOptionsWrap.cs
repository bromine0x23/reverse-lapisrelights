using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LuaInterface;
using UnityEngine;

public class DG_Tweening_Core_TweenerCore_string_string_DG_Tweening_Plugins_Options_StringOptionsWrap
{
    // RVA: 0x205B0AC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TweenerCore<string, string, StringOptions>), typeof(Tweener), "TweenerCore_string_string_DG_Tweening_Plugins_Options_StringOptions");
        L.RegFunction("ChangeStartValue", ChangeStartValue);
        L.RegFunction("ChangeEndValue", ChangeEndValue);
        L.RegFunction("ChangeValues", ChangeValues);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("startValue", get_startValue, set_startValue);
        L.RegVar("endValue", get_endValue, set_endValue);
        L.RegVar("changeValue", get_changeValue, set_changeValue);
        L.RegVar("plugOptions", get_plugOptions, set_plugOptions);
        L.RegVar("getter", get_getter, set_getter);
        L.RegVar("setter", get_setter, set_setter);
        L.EndClass();
    }

    // RVA: 0x2058DA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeStartValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3)
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<string,string,DG.Tweening.Plugins.Options.StringOptions>.ChangeStartValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205913C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeEndValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<string,string,DG.Tweening.Plugins.Options.StringOptions>.ChangeEndValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20597F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<string, string, StringOptions>)ToLua.CheckObject<TweenerCore<string, string, StringOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<string,string,DG.Tweening.Plugins.Options.StringOptions>.ChangeValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2059BD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((TweenerCore<string, string, StringOptions>)o).startValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x2059D98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((TweenerCore<string, string, StringOptions>)o).endValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x2059F5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((TweenerCore<string, string, StringOptions>)o).changeValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x205A120
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TweenerCore<string, string, StringOptions>)o).plugOptions);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x205A2DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<string, string, StringOptions>)o).getter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x205A47C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<string, string, StringOptions>)o).setter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x205A61C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<string, string, StringOptions>)o).startValue = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x205A7C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<string, string, StringOptions>)o).endValue = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x205A964
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<string, string, StringOptions>)o).changeValue = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x205AB08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<string, string, StringOptions>)o).plugOptions = StackTraits<StringOptions>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x205AD14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<string, string, StringOptions>)o).getter = (DOGetter<string>)ToLua.CheckDelegate<DOGetter<string>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x205AEE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<string, string, StringOptions>)o).setter = (DOSetter<string>)ToLua.CheckDelegate<DOSetter<string>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x205B4F0
    public DG_Tweening_Core_TweenerCore_string_string_DG_Tweening_Plugins_Options_StringOptionsWrap() { }
}
