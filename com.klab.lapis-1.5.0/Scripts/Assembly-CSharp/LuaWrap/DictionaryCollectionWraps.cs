// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_Collections_Generic_Dictionary_KeyCollectionWrap /
//  System_Collections_Generic_Dictionary_ValueCollectionWrap
//  来源：dump_model.json + IDA ARM64（0x234A42C / 0x234B130 等）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_Dictionary_KeyCollectionWrap
{
    // RVA: 0x234A42C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dictionary<,>.KeyCollection), null, "KeyCollection");
        L.RegFunction("CopyTo", CopyTo);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("New", _CreateSystem_Collections_Generic_Dictionary_KeyCollection);
        L.RegVar("Count", get_Count, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x234994C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_Dictionary_KeyCollection(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
            {
                LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: System.Collections.Generic.Dictionary.KeyCollection.New");
                return 0;
            }

            Type argType;
            object dict = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out argType);
            Type collectionType = typeof(Dictionary<,>.KeyCollection)
                .MakeGenericType(argType.GetGenericArguments());
            object obj = Activator.CreateInstance(collectionType, dict);
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2349C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.ToObject(L, 1);
            Array array = ToLua.ToObject(L, 2) as Array;
            int index = (int)LuaDLL.luaL_checknumber(L, 3);
            ((ICollection)obj).CopyTo(array, index);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2349F14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((IEnumerable)obj).GetEnumerator());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234A1AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        try
        {
            object obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ICollection)obj).Count);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234A644
    public System_Collections_Generic_Dictionary_KeyCollectionWrap() { }
}

public class System_Collections_Generic_Dictionary_ValueCollectionWrap
{
    // RVA: 0x234B130
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dictionary<,>.ValueCollection), null, "ValueCollection");
        L.RegFunction("CopyTo", CopyTo);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("New", _CreateSystem_Collections_Generic_Dictionary_ValueCollection);
        L.RegVar("Count", get_Count, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x234A64C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_Dictionary_ValueCollection(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
            {
                LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: System.Collections.Generic.Dictionary.ValueCollection.New");
                return 0;
            }

            Type argType;
            object dict = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out argType);
            Type collectionType = typeof(Dictionary<,>.ValueCollection)
                .MakeGenericType(argType.GetGenericArguments());
            object obj = Activator.CreateInstance(collectionType, dict);
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234A900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.ToObject(L, 1);
            Array array = ToLua.ToObject(L, 2) as Array;
            int index = (int)LuaDLL.luaL_checknumber(L, 3);
            ((ICollection)obj).CopyTo(array, index);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234AC18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((IEnumerable)obj).GetEnumerator());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234AEB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        try
        {
            object obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ICollection)obj).Count);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x234B348
    public System_Collections_Generic_Dictionary_ValueCollectionWrap() { }
}
