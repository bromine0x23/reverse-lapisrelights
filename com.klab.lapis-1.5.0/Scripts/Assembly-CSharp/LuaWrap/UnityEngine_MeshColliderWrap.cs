// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2323F1C
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_MeshColliderWrap
{
    // RVA: 0x2323C58
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MeshCollider), typeof(Collider), null);
        L.RegFunction("New", _CreateUnityEngine_MeshCollider);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("sharedMesh", get_sharedMesh, set_sharedMesh);
        L.RegVar("convex", get_convex, set_convex);
        L.RegVar("cookingOptions", get_cookingOptions, set_cookingOptions);
        L.EndClass();
    }

    // RVA: 0x2322CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_MeshCollider(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.MeshCollider.New");
            ToLua.Push(L, new MeshCollider());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2322EA8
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

    // RVA: 0x23230EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sharedMesh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Mesh ret = ((MeshCollider)o).sharedMesh;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sharedMesh on a nil value"); }
    }

    // RVA: 0x23232A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_convex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((MeshCollider)o).convex;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index convex on a nil value"); }
    }

    // RVA: 0x2323478
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cookingOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            MeshColliderCookingOptions ret = ((MeshCollider)o).cookingOptions;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cookingOptions on a nil value"); }
    }

    // RVA: 0x2323644
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sharedMesh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MeshCollider)o).sharedMesh = (Mesh)ToLua.CheckObject(L, 2, typeof(Mesh));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sharedMesh on a nil value"); }
    }

    // RVA: 0x2323860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_convex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MeshCollider)o).convex = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index convex on a nil value"); }
    }

    // RVA: 0x2323A34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cookingOptions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MeshCollider)o).cookingOptions = (MeshColliderCookingOptions)ToLua.CheckObject(L, 2, typeof(MeshColliderCookingOptions));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index cookingOptions on a nil value"); }
    }

}
