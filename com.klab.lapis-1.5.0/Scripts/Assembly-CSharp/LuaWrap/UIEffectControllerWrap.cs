// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19DF538
using System;
using LuaInterface;
using UnityEngine;

public class UIEffectControllerWrap
{
    // RVA: 0x19DF29C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIEffectController), typeof(MonoBehaviour), null);
        L.RegFunction("StopMonitorCoroutine", StopMonitorCoroutine);
        L.RegFunction("Play", Play);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onComplete", get_onComplete, set_onComplete);
        L.RegVar("needShowWhenComplete", get_needShowWhenComplete, set_needShowWhenComplete);
        L.EndClass();
    }

    // RVA: 0x19DE5A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopMonitorCoroutine(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIEffectController obj = (UIEffectController)ToLua.CheckObject<UIEffectController>(L, 1);
            obj.StopMonitorCoroutine();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DE744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            UIEffectController obj = (UIEffectController)ToLua.CheckObject<UIEffectController>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.Play(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19DE958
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

    // RVA: 0x19DEB9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UIEffectController)o).onComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onComplete on a nil value"); }
    }

    // RVA: 0x19DED3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_needShowWhenComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((UIEffectController)o).needShowWhenComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index needShowWhenComplete on a nil value"); }
    }

    // RVA: 0x19DEF04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIEffectController)o).onComplete = (Action)ToLua.CheckDelegate<Action>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onComplete on a nil value"); }
    }

    // RVA: 0x19DF0D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_needShowWhenComplete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIEffectController)o).needShowWhenComplete = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index needShowWhenComplete on a nil value"); }
    }

    // RVA: 0x19DF538
    public UIEffectControllerWrap()
    {
    }
}
