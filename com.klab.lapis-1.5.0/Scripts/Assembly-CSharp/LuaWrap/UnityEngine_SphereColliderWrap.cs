// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16D98CC
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_SphereColliderWrap
{
    // RVA: 0x16D9670
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SphereCollider), typeof(Collider), null);
        L.RegFunction("New", _CreateUnityEngine_SphereCollider);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("center", get_center, set_center);
        L.RegVar("radius", get_radius, set_radius);
        L.EndClass();
    }

    // RVA: 0x16D8B68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_SphereCollider(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.SphereCollider.New");
            ToLua.Push(L, new SphereCollider());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D8D20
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

    // RVA: 0x16D8F64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((SphereCollider)o).center;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x16D9110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_radius(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((SphereCollider)o).radius;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index radius on a nil value"); }
    }

    // RVA: 0x16D92F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SphereCollider)o).center = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x16D949C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_radius(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SphereCollider)o).radius = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index radius on a nil value"); }
    }

}
