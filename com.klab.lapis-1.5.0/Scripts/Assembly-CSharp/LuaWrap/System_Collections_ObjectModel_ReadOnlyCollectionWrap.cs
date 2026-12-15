// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1E6CF60
using System;
using System.Collections;
using System.Collections.ObjectModel;
using LuaInterface;

public class System_Collections_ObjectModel_ReadOnlyCollectionWrap
{
    // RVA: 0x1E6CC90
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ReadOnlyCollection<>), typeof(object), "ReadOnlyCollection");
        L.RegFunction("Contains", Contains);
        L.RegFunction("CopyTo", CopyTo);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("IndexOf", IndexOf);
        L.RegFunction(".geti", get_Item);
        L.RegFunction("get_Item", get_Item);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x1E6BC24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type argType;
            object obj = ToLua.CheckGenericObject(L, 1, typeof(ReadOnlyCollection<>), out argType);
            object arg0 = ToLua.CheckVarObject(L, 2, argType);
            bool ret = (bool)LuaMethodCache.CallSingleMethod("Contains", obj, new object[] { arg0 });
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E6BEE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Type argType;
            object obj = ToLua.CheckGenericObject(L, 1, typeof(ReadOnlyCollection<>), out argType);
            object arg0 = ToLua.CheckObject(L, 2, argType.MakeArrayType());
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
            LuaMethodCache.CallSingleMethod("CopyTo", obj, new object[] { arg0, arg1 });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E6C1F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(ReadOnlyCollection<>));
            IEnumerator ret = (IEnumerator)LuaMethodCache.CallSingleMethod("GetEnumerator", obj,
                Array.Empty<object>());
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E6C48C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type argType;
            object obj = ToLua.CheckGenericObject(L, 1, typeof(ReadOnlyCollection<>), out argType);
            object arg0 = ToLua.CheckVarObject(L, 2, argType);
            int ret = (int)LuaMethodCache.CallSingleMethod("IndexOf", obj, new object[] { arg0 });
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E6C744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(ReadOnlyCollection<>));
            int index = (int)LuaDLL.luaL_checknumber(L, 2);
            int ret = (int)LuaMethodCache.CallSingleMethod("get_Item", obj, new object[] { index });
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E6CA10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = (int)LuaMethodCache.CallSingleMethod("get_Count", o, Array.Empty<object>());
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x1E6CF60
    public System_Collections_ObjectModel_ReadOnlyCollectionWrap()
    {
    }
}
