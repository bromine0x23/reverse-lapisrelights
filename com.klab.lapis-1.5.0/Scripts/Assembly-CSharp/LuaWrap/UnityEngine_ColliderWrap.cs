// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23D9BD0
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_ColliderWrap
{
    // RVA: 0x23D96F4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Collider), typeof(Component), null);
        L.RegFunction("ClosestPoint", ClosestPoint);
        L.RegFunction("Raycast", Raycast);
        L.RegFunction("ClosestPointOnBounds", ClosestPointOnBounds);
        L.RegFunction("New", _CreateUnityEngine_Collider);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("enabled", get_enabled, set_enabled);
        L.RegVar("attachedRigidbody", get_attachedRigidbody, null);
        L.RegVar("isTrigger", get_isTrigger, set_isTrigger);
        L.RegVar("contactOffset", get_contactOffset, set_contactOffset);
        L.RegVar("bounds", get_bounds, null);
        L.RegVar("sharedMaterial", get_sharedMaterial, set_sharedMaterial);
        L.RegVar("material", get_material, set_material);
        L.EndClass();
    }

    // RVA: 0x23D76C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Collider(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Collider.New");
            ToLua.Push(L, new Collider());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D7880
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClosestPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Collider obj = (Collider)ToLua.CheckObject<Collider>(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 2);
            Vector3 ret = obj.ClosestPoint(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D7A40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Raycast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Collider obj = (Collider)ToLua.CheckObject<Collider>(L, 1);
            Ray arg0 = ToLua.ToRay(L, 2);
            float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
            RaycastHit arg1;
            bool ret = obj.Raycast(arg0, out arg1, arg2);
            LuaDLL.lua_pushboolean(L, ret);
            if (ret)
                ToLua.Push(L, arg1);
            else
                LuaDLL.lua_pushnil(L);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D7D20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClosestPointOnBounds(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Collider obj = (Collider)ToLua.CheckObject<Collider>(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 2);
            Vector3 ret = obj.ClosestPointOnBounds(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D7EE0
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

    // RVA: 0x23D8124
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Collider)o).enabled;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enabled on a nil value"); }
    }

    // RVA: 0x23D8D80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enabled(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Collider)o).enabled = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enabled on a nil value"); }
    }

    // RVA: 0x23D82F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_attachedRigidbody(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Rigidbody ret = ((Collider)o).attachedRigidbody;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index attachedRigidbody on a nil value"); }
    }

    // RVA: 0x23D84A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isTrigger(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Collider)o).isTrigger;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isTrigger on a nil value"); }
    }

    // RVA: 0x23D8F54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isTrigger(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Collider)o).isTrigger = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isTrigger on a nil value"); }
    }

    // RVA: 0x23D867C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_contactOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Collider)o).contactOffset;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index contactOffset on a nil value"); }
    }

    // RVA: 0x23D9128
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_contactOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Collider)o).contactOffset = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index contactOffset on a nil value"); }
    }

    // RVA: 0x23D885C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Bounds ret = ((Collider)o).bounds;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index bounds on a nil value"); }
    }

    // RVA: 0x23D8A20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sharedMaterial(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            PhysicMaterial ret = ((Collider)o).sharedMaterial;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sharedMaterial on a nil value"); }
    }

    // RVA: 0x23D92FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sharedMaterial(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Collider)o).sharedMaterial = (PhysicMaterial)ToLua.CheckObject<PhysicMaterial>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sharedMaterial on a nil value"); }
    }

    // RVA: 0x23D8BD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            PhysicMaterial ret = ((Collider)o).material;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

    // RVA: 0x23D94F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Collider)o).material = (PhysicMaterial)ToLua.CheckObject<PhysicMaterial>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

}
