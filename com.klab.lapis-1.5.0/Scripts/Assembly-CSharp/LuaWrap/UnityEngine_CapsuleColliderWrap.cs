// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23D4250
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_CapsuleColliderWrap
{
    // RVA: 0x23D3F24
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CapsuleCollider), typeof(Collider), null);
        L.RegFunction("New", _CreateUnityEngine_CapsuleCollider);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("center", get_center, set_center);
        L.RegVar("radius", get_radius, set_radius);
        L.RegVar("height", get_height, set_height);
        L.RegVar("direction", get_direction, set_direction);
        L.EndClass();
    }

    // RVA: 0x23D2CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_CapsuleCollider(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.CapsuleCollider.New");
            ToLua.Push(L, new CapsuleCollider());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D2E78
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

    // RVA: 0x23D30BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((CapsuleCollider)o).center;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x23D3268
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_radius(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CapsuleCollider)o).radius;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index radius on a nil value"); }
    }

    // RVA: 0x23D3448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CapsuleCollider)o).height;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23D3628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_direction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((CapsuleCollider)o).direction;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index direction on a nil value"); }
    }

    // RVA: 0x23D37FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CapsuleCollider)o).center = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x23D39A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_radius(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CapsuleCollider)o).radius = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index radius on a nil value"); }
    }

    // RVA: 0x23D3B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CapsuleCollider)o).height = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23D3D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_direction(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CapsuleCollider)o).direction = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index direction on a nil value"); }
    }

}
