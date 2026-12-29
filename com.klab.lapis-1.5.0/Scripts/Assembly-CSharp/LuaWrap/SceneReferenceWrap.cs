// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x194BD28
using System;
using LuaInterface;

public class SceneReferenceWrap
{
    // RVA: 0x194B79C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SceneReference), typeof(object), null);
        L.RegFunction("ClearCache", ClearCache);
        L.RegFunction("ClearTypeCache", ClearTypeCache);
        L.RegFunction("Resolve", Resolve);
        L.RegFunction("Clone", Clone);
        L.RegFunction("New", _CreateSceneReference);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("GUID", get_GUID, set_GUID);
        L.RegVar("DyamicName", get_DyamicName, set_DyamicName);
        L.RegVar("Dynamic", get_Dynamic, set_Dynamic);
        L.RegVar("TypeName", get_TypeName, set_TypeName);
        L.RegVar("RefObj", get_RefObj, set_RefObj);
        L.RegVar("ResolvedObj", get_ResolvedObj, set_ResolvedObj);
        L.RegVar("Identity", get_Identity, set_Identity);
        L.RegVar("Type", get_Type, set_Type);
        L.EndClass();
    }

    // RVA: 0x194936C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSceneReference(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: SceneReference.New");
            ToLua.PushObject(L, new SceneReference());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1949520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearCache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SceneReference obj = (SceneReference)ToLua.CheckObject<SceneReference>(L, 1);
            obj.ClearCache();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19496A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearTypeCache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SceneReference obj = (SceneReference)ToLua.CheckObject<SceneReference>(L, 1);
            obj.ClearTypeCache();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1949828
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Resolve(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SceneReference obj = (SceneReference)ToLua.CheckObject<SceneReference>(L, 1);
            ToLua.Push(L, obj.Resolve());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19499F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SceneReference obj = (SceneReference)ToLua.CheckObject<SceneReference>(L, 1);
            ToLua.PushObject(L, obj.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1949BC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GUID(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((SceneReference)o).GUID);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index GUID on a nil value"); }
    }

    // RVA: 0x1949D84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DyamicName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((SceneReference)o).DyamicName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DyamicName on a nil value"); }
    }

    // RVA: 0x1949F48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Dynamic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SceneReference)o).Dynamic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Dynamic on a nil value"); }
    }

    // RVA: 0x194A110
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TypeName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((SceneReference)o).TypeName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TypeName on a nil value"); }
    }

    // RVA: 0x194A2D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RefObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SceneReference)o).RefObj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RefObj on a nil value"); }
    }

    // RVA: 0x194A474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ResolvedObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SceneReference)o).ResolvedObj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ResolvedObj on a nil value"); }
    }

    // RVA: 0x194A614
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Identity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((SceneReference)o).Identity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Identity on a nil value"); }
    }

    // RVA: 0x194A7D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((SceneReference)o).Type);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Type on a nil value"); }
    }

    // RVA: 0x194A99C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_GUID(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).GUID = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index GUID on a nil value"); }
    }

    // RVA: 0x194AB40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DyamicName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).DyamicName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DyamicName on a nil value"); }
    }

    // RVA: 0x194ACE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Dynamic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).Dynamic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Dynamic on a nil value"); }
    }

    // RVA: 0x194AEB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_TypeName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).TypeName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TypeName on a nil value"); }
    }

    // RVA: 0x194B054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RefObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).RefObj = (ReferenceObject)ToLua.CheckObject<ReferenceObject>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RefObj on a nil value"); }
    }

    // RVA: 0x194B23C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ResolvedObj(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).ResolvedObj = (UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ResolvedObj on a nil value"); }
    }

    // RVA: 0x194B424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Identity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).Identity = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Identity on a nil value"); }
    }

    // RVA: 0x194B5E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SceneReference)o).Type = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Type on a nil value"); }
    }
}
