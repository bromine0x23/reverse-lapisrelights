// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1422A28
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_BehaviourWrap
{
    // RVA: 0x14227F0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Behaviour), typeof(Component), null);
        L.RegFunction("New", _CreateUnityEngine_Behaviour);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("enabled", get_enabled, set_enabled);
        L.RegVar("isActiveAndEnabled", get_isActiveAndEnabled, null);
        L.EndClass();
    }

    // RVA: 0x1421E78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Behaviour(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Behaviour.New");
            ToLua.Push(L, new Behaviour());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1422030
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

    // RVA: 0x1422274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Behaviour)o).enabled;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enabled on a nil value"); }
    }

    // RVA: 0x1422448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isActiveAndEnabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Behaviour)o).isActiveAndEnabled;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isActiveAndEnabled on a nil value"); }
    }

    // RVA: 0x142261C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Behaviour)o).enabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enabled on a nil value"); }
    }
}
