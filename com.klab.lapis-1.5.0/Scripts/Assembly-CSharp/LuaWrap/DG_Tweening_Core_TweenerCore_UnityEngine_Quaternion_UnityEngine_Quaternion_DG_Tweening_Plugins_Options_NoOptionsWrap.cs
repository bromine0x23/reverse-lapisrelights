using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LuaInterface;
using UnityEngine;

public class DG_Tweening_Core_TweenerCore_UnityEngine_Quaternion_UnityEngine_Quaternion_DG_Tweening_Plugins_Options_NoOptionsWrap
{
    // RVA: 0x21EF88C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TweenerCore<Quaternion, Quaternion, NoOptions>), typeof(Tweener), "TweenerCore_UnityEngine_Quaternion_UnityEngine_Quaternion_DG_Tweening_Plugins_Options_NoOptions");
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

    // RVA: 0x21ED5DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeStartValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3)
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion,UnityEngine.Quaternion,DG.Tweening.Plugins.Options.NoOptions>.ChangeStartValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21ED978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeEndValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion,UnityEngine.Quaternion,DG.Tweening.Plugins.Options.NoOptions>.ChangeEndValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21EE034
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<Quaternion, Quaternion, NoOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Quaternion, NoOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion,UnityEngine.Quaternion,DG.Tweening.Plugins.Options.NoOptions>.ChangeValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21EE410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).startValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21EE5BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).endValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21EE768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).changeValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21EE914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).plugOptions);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21EEABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).getter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21EEC5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).setter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21EEDFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).startValue = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21EEFAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).endValue = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21EF15C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).changeValue = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21EF30C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).plugOptions = StackTraits<NoOptions>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21EF4F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).getter = (DOGetter<Quaternion>)ToLua.CheckDelegate<DOGetter<Quaternion>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21EF6C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Quaternion, NoOptions>)o).setter = (DOSetter<Quaternion>)ToLua.CheckDelegate<DOSetter<Quaternion>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21EFCD0
    public DG_Tweening_Core_TweenerCore_UnityEngine_Quaternion_UnityEngine_Quaternion_DG_Tweening_Plugins_Options_NoOptionsWrap() { }
}
