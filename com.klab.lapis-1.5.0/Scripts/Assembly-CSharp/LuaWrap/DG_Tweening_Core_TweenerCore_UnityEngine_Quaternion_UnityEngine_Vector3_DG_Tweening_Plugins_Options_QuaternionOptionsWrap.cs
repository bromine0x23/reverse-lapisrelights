using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LuaInterface;
using UnityEngine;

public class DG_Tweening_Core_TweenerCore_UnityEngine_Quaternion_UnityEngine_Vector3_DG_Tweening_Plugins_Options_QuaternionOptionsWrap
{
    // RVA: 0x21F1FA0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TweenerCore<Quaternion, Vector3, QuaternionOptions>), typeof(Tweener), "TweenerCore_UnityEngine_Quaternion_UnityEngine_Vector3_DG_Tweening_Plugins_Options_QuaternionOptions");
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

    // RVA: 0x21EFCD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeStartValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3)
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion,UnityEngine.Vector3,DG.Tweening.Plugins.Options.QuaternionOptions>.ChangeStartValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F0074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeEndValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion,UnityEngine.Vector3,DG.Tweening.Plugins.Options.QuaternionOptions>.ChangeEndValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F0730
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<Quaternion, Vector3, QuaternionOptions>)ToLua.CheckObject<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion,UnityEngine.Vector3,DG.Tweening.Plugins.Options.QuaternionOptions>.ChangeValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F0B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).startValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21F0CB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).endValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21F0E5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).changeValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21F1004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).plugOptions);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21F11BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).getter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21F135C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).setter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21F14FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).startValue = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21F16A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).endValue = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21F1854
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).changeValue = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21F1A00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).plugOptions = StackTraits<QuaternionOptions>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21F1C08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).getter = (DOGetter<Quaternion>)ToLua.CheckDelegate<DOGetter<Quaternion>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21F1DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Quaternion, Vector3, QuaternionOptions>)o).setter = (DOSetter<Quaternion>)ToLua.CheckDelegate<DOSetter<Quaternion>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21F23E4
    public DG_Tweening_Core_TweenerCore_UnityEngine_Quaternion_UnityEngine_Vector3_DG_Tweening_Plugins_Options_QuaternionOptionsWrap() { }
}
