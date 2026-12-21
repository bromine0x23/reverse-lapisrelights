using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LuaInterface;
using UnityEngine;

public class DG_Tweening_Core_TweenerCore_float_float_DG_Tweening_Plugins_Options_FloatOptionsWrap
{
    // RVA: 0x21F6E40
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TweenerCore<float, float, FloatOptions>), typeof(Tweener), "TweenerCore_float_float_DG_Tweening_Plugins_Options_FloatOptions");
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

    // RVA: 0x21F4AD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeStartValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3)
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<float,float,DG.Tweening.Plugins.Options.FloatOptions>.ChangeStartValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F4E6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeEndValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<float,float,DG.Tweening.Plugins.Options.FloatOptions>.ChangeEndValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F5528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<float, float, FloatOptions>)ToLua.CheckObject<TweenerCore<float, float, FloatOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<float,float,DG.Tweening.Plugins.Options.FloatOptions>.ChangeValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F5904
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TweenerCore<float, float, FloatOptions>)o).startValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21F5AD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TweenerCore<float, float, FloatOptions>)o).endValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21F5CA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((TweenerCore<float, float, FloatOptions>)o).changeValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21F5E74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TweenerCore<float, float, FloatOptions>)o).plugOptions);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21F601C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<float, float, FloatOptions>)o).getter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21F61BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<float, float, FloatOptions>)o).setter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21F635C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<float, float, FloatOptions>)o).startValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21F6528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<float, float, FloatOptions>)o).endValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21F66F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<float, float, FloatOptions>)o).changeValue = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21F68C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<float, float, FloatOptions>)o).plugOptions = StackTraits<FloatOptions>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21F6AA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<float, float, FloatOptions>)o).getter = (DOGetter<float>)ToLua.CheckDelegate<DOGetter<float>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21F6C74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<float, float, FloatOptions>)o).setter = (DOSetter<float>)ToLua.CheckDelegate<DOSetter<float>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21F7284
    public DG_Tweening_Core_TweenerCore_float_float_DG_Tweening_Plugins_Options_FloatOptionsWrap() { }
}
