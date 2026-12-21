using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LuaInterface;
using UnityEngine;

public class DG_Tweening_Core_TweenerCore_UnityEngine_Vector3_UnityEngine_Vector3_DG_Tweening_Plugins_Options_VectorOptionsWrap
{
    // RVA: 0x21F4684
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TweenerCore<Vector3, Vector3, VectorOptions>), typeof(Tweener), "TweenerCore_UnityEngine_Vector3_UnityEngine_Vector3_DG_Tweening_Plugins_Options_VectorOptions");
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

    // RVA: 0x21F23EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeStartValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3)
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeStartValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Vector3,UnityEngine.Vector3,DG.Tweening.Plugins.Options.VectorOptions>.ChangeStartValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F2788
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeEndValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Vector3,UnityEngine.Vector3,DG.Tweening.Plugins.Options.VectorOptions>.ChangeEndValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F2E44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                var obj = (TweenerCore<Vector3, Vector3, VectorOptions>)ToLua.CheckObject<TweenerCore<Vector3, Vector3, VectorOptions>>(L, 1);
                ToLua.PushObject(L, obj.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Core.TweenerCore<UnityEngine.Vector3,UnityEngine.Vector3,DG.Tweening.Plugins.Options.VectorOptions>.ChangeValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21F3220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Vector3, Vector3, VectorOptions>)o).startValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21F33C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Vector3, Vector3, VectorOptions>)o).endValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21F3570
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Vector3, Vector3, VectorOptions>)o).changeValue);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21F3718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((TweenerCore<Vector3, Vector3, VectorOptions>)o).plugOptions);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21F38C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Vector3, Vector3, VectorOptions>)o).getter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21F3A60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((TweenerCore<Vector3, Vector3, VectorOptions>)o).setter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21F3C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_startValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Vector3, Vector3, VectorOptions>)o).startValue = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index startValue on a nil value"); }
    }

    // RVA: 0x21F3DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_endValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Vector3, Vector3, VectorOptions>)o).endValue = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index endValue on a nil value"); }
    }

    // RVA: 0x21F3F58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_changeValue(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Vector3, Vector3, VectorOptions>)o).changeValue = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index changeValue on a nil value"); }
    }

    // RVA: 0x21F4104
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_plugOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Vector3, Vector3, VectorOptions>)o).plugOptions = StackTraits<VectorOptions>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index plugOptions on a nil value"); }
    }

    // RVA: 0x21F42EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_getter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Vector3, Vector3, VectorOptions>)o).getter = (DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index getter on a nil value"); }
    }

    // RVA: 0x21F44B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_setter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((TweenerCore<Vector3, Vector3, VectorOptions>)o).setter = (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setter on a nil value"); }
    }

    // RVA: 0x21F4AC8
    public DG_Tweening_Core_TweenerCore_UnityEngine_Vector3_UnityEngine_Vector3_DG_Tweening_Plugins_Options_VectorOptionsWrap() { }
}
