using System;
using LuaInterface;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

public class System_Collections_Generic_DictionaryWrap
{
    // RVA: 0x1ADBDD0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Dictionary<,>), typeof(object), "Dictionary");
        L.RegFunction("get_Item", get_Item);
        L.RegFunction("set_Item", set_Item);
        L.RegFunction(".geti", _geti);
        L.RegFunction(".seti", _seti);
        L.RegFunction("Add", Add);
        L.RegFunction("Clear", Clear);
        L.RegFunction("ContainsKey", ContainsKey);
        L.RegFunction("ContainsValue", ContainsValue);
        L.RegFunction("GetObjectData", GetObjectData);
        L.RegFunction("OnDeserialization", OnDeserialization);
        L.RegFunction("Remove", Remove);
        L.RegFunction("TryGetValue", TryGetValue);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("this", _this);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Count", get_Count, null);
        L.RegVar("Comparer", get_Comparer, null);
        L.RegVar("Keys", get_Keys, null);
        L.RegVar("Values", get_Values, null);
        L.EndClass();
    }

    // RVA: 0x1AD8AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType);
            ToLua.Push(L, LuaMethodCache.CallSingleMethod("get_Item", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD8D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType, out Type valueType);
            LuaMethodCache.CallSingleMethod("set_Item", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType), ToLua.CheckVarObject(L, 3, valueType) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD9004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _this(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushvalue(L, 1);
            LuaDLL.tolua_bindthis(L, _get_this, _set_this);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD918C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType);
            ToLua.Push(L, LuaMethodCache.CallSingleMethod("get_Item", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD93EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType, out Type valueType);
            LuaMethodCache.CallSingleMethod("set_Item", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType), ToLua.CheckVarObject(L, 3, valueType) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD96A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _geti(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType);
            if (keyType != typeof(int))
            {
                LuaDLL.lua_pushnil(L);
                return 1;
            }
            ToLua.Push(L, LuaMethodCache.CallSingleMethod("get_Item", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD9988
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _seti(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType, out Type valueType);
            if (keyType != typeof(int)) return 0;
            LuaMethodCache.CallSingleMethod("set_Item", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType), ToLua.CheckVarObject(L, 3, valueType) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD9C90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType, out Type valueType);
            LuaMethodCache.CallSingleMethod("Add", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType), ToLua.CheckVarObject(L, 3, valueType) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD9F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>));
            LuaMethodCache.CallSingleMethod("Clear", obj, Array.Empty<object>());
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADA190
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ContainsKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType);
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallSingleMethod("ContainsKey", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADA448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ContainsValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType, out Type valueType);
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallSingleMethod("ContainsValue", obj, new object[] { ToLua.CheckVarObject(L, 2, valueType) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADA704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObjectData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>));
            LuaMethodCache.CallSingleMethod("GetObjectData", obj, new object[] { ToLua.CheckObject(L, 2, typeof(SerializationInfo)), ToLua.CheckObject(L, 3, typeof(StreamingContext)) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADAA4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnDeserialization(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>));
            LuaMethodCache.CallSingleMethod("OnDeserialization", obj, new object[] { ToLua.ToVarObject(L, 2) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADAC84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType);
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallSingleMethod("Remove", obj, new object[] { ToLua.CheckVarObject(L, 2, keyType) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADAF3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TryGetValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>), out Type keyType);
            object[] args = new object[] { ToLua.CheckVarObject(L, 2, keyType), null };
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallSingleMethod("TryGetValue", obj, args));
            ToLua.Push(L, args[1]);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADB240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(Dictionary<,>));
            ToLua.Push(L, (IEnumerator)LuaMethodCache.CallSingleMethod("GetEnumerator", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ADB4D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallSingleMethod("get_Count", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x1ADB758
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Comparer(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, LuaMethodCache.CallSingleMethod("get_Comparer", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Comparer on a nil value"); }
    }

    // RVA: 0x1ADB980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Keys(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, LuaMethodCache.CallSingleMethod("get_Keys", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Keys on a nil value"); }
    }

    // RVA: 0x1ADBBA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Values(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, LuaMethodCache.CallSingleMethod("get_Values", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Values on a nil value"); }
    }

    // RVA: 0x1ADC378
    public System_Collections_Generic_DictionaryWrap() { }
}
