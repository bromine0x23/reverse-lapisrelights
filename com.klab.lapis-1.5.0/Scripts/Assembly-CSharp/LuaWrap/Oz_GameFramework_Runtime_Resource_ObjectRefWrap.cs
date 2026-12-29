// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20A2D44
using System;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;

public class Oz_GameFramework_Runtime_Resource_ObjectRefWrap
{
    // RVA: 0x20A2B48
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ObjectRef), typeof(object), null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("RefCount", get_RefCount, null);
        L.RegVar("DontDisposeOnUnloadAll", get_DontDisposeOnUnloadAll, set_DontDisposeOnUnloadAll);
        L.RegVar("IsVaild", get_IsVaild, null);
        L.EndClass();
    }

    // RVA: 0x20A2414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RefCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((ObjectRef)o).RefCount;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RefCount on a nil value"); }
    }

    // RVA: 0x20A25D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DontDisposeOnUnloadAll(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((ObjectRef)o).DontDisposeOnUnloadAll;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DontDisposeOnUnloadAll on a nil value"); }
    }

    // RVA: 0x20A27A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsVaild(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((ObjectRef)o).IsVaild;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsVaild on a nil value"); }
    }

    // RVA: 0x20A2974
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_DontDisposeOnUnloadAll(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ObjectRef)o).DontDisposeOnUnloadAll = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index DontDisposeOnUnloadAll on a nil value"); }
    }
}
