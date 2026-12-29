// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1733E98
using System;
using System.Collections.Generic;
using LuaInterface;

public class UIParamComponentWrap
{
    // RVA: 0x1733C7C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIParamComponent), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("paramList", get_paramList, set_paramList);
        L.RegVar("index", get_index, set_index);
        L.EndClass();
    }

    // RVA: 0x17332DC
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

    // RVA: 0x1733520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_paramList(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((UIParamComponent)o).paramList);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index paramList on a nil value"); }
    }

    // RVA: 0x17336C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((UIParamComponent)o).index);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index index on a nil value"); }
    }

    // RVA: 0x173388C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_paramList(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIParamComponent)o).paramList = (List<object>)ToLua.CheckObject(L, 2, typeof(List<object>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index paramList on a nil value"); }
    }

    // RVA: 0x1733AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_index(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIParamComponent)o).index = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index index on a nil value"); }
    }
}
