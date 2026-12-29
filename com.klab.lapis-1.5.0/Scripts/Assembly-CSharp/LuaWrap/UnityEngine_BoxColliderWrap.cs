// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1423738
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_BoxColliderWrap
{
    // RVA: 0x14234DC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BoxCollider), typeof(Collider), null);
        L.RegFunction("New", _CreateUnityEngine_BoxCollider);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("center", get_center, set_center);
        L.RegVar("size", get_size, set_size);
        L.EndClass();
    }

    // RVA: 0x1422A30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_BoxCollider(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.BoxCollider.New");
            ToLua.Push(L, new BoxCollider());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1422BE8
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

    // RVA: 0x1422E2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((BoxCollider)o).center;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x1422FD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((BoxCollider)o).size;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index size on a nil value"); }
    }

    // RVA: 0x1423184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BoxCollider)o).center = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x1423330
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_size(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BoxCollider)o).size = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index size on a nil value"); }
    }

}
