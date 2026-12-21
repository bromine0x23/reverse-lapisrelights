using System;
using LuaInterface;
using System.Collections;
using System.Collections.Generic;

public class System_Collections_Generic_ListWrap
{
    // RVA: 0x2357EFC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(List<>), typeof(object), "List");
        L.RegFunction("Add", Add);
        L.RegFunction("AddRange", AddRange);
        L.RegFunction("AsReadOnly", AsReadOnly);
        L.RegFunction("BinarySearch", BinarySearch);
        L.RegFunction("Clear", Clear);
        L.RegFunction("Contains", Contains);
        L.RegFunction("CopyTo", CopyTo);
        L.RegFunction("Exists", Exists);
        L.RegFunction("Find", Find);
        L.RegFunction("FindAll", FindAll);
        L.RegFunction("FindIndex", FindIndex);
        L.RegFunction("FindLast", FindLast);
        L.RegFunction("FindLastIndex", FindLastIndex);
        L.RegFunction("ForEach", ForEach);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("GetRange", GetRange);
        L.RegFunction("IndexOf", IndexOf);
        L.RegFunction("Insert", Insert);
        L.RegFunction("InsertRange", InsertRange);
        L.RegFunction("LastIndexOf", LastIndexOf);
        L.RegFunction("Remove", Remove);
        L.RegFunction("RemoveAll", RemoveAll);
        L.RegFunction("RemoveAt", RemoveAt);
        L.RegFunction("RemoveRange", RemoveRange);
        L.RegFunction("Reverse", Reverse);
        L.RegFunction("Sort", Sort);
        L.RegFunction("ToArray", ToArray);
        L.RegFunction("TrimExcess", TrimExcess);
        L.RegFunction("TrueForAll", TrueForAll);
        L.RegFunction("get_Item", get_Item);
        L.RegFunction("set_Item", set_Item);
        L.RegFunction(".geti", get_Item);
        L.RegFunction(".seti", set_Item);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Capacity", get_Capacity, set_Capacity);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x234F464
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaMethodCache.CallSingleMethod("Add", obj, new object[] { ToLua.CheckVarObject(L, 2, element) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234F6AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaMethodCache.CallSingleMethod("AddRange", obj, new object[] { ToLua.CheckObject(L, 2, typeof(IEnumerable<>).MakeGenericType(element)) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234F99C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AsReadOnly(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            ToLua.Push(L, LuaMethodCache.CallSingleMethod("AsReadOnly", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x234FC0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("BinarySearch", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.CheckVarObject(L, 4, element), ToLua.CheckObject(L, 5, typeof(IComparer<>).MakeGenericType(element)) }));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("BinarySearch", obj, new object[] { ToLua.CheckVarObject(L, 2, element), ToLua.CheckObject(L, 3, typeof(IComparer<>).MakeGenericType(element)) }));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("BinarySearch", obj, new object[] { ToLua.CheckVarObject(L, 2, element) }));
                return 1;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.BinarySearch", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2350550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            LuaMethodCache.CallSingleMethod("Clear", obj, Array.Empty<object>());
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x235079C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallSingleMethod("Contains", obj, new object[] { ToLua.CheckVarObject(L, 2, element) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2350A58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 5)
            {
                LuaMethodCache.CallMethod("CopyTo", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckObject(L, 3, element.MakeArrayType()), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5) });
                return 0;
            }
            if (count == 3)
            {
                LuaMethodCache.CallMethod("CopyTo", obj, new object[] { ToLua.CheckObject(L, 2, element.MakeArrayType()), (int)LuaDLL.luaL_checknumber(L, 3) });
                return 0;
            }
            if (count == 2)
            {
                LuaMethodCache.CallMethod("CopyTo", obj, new object[] { ToLua.CheckObject(L, 2, element.MakeArrayType()) });
                return 0;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.CopyTo", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23511B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Exists(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallMethod("Exists", obj, new object[] { ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 2) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2351510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            ToLua.Push(L, LuaMethodCache.CallMethod("Find", obj, new object[] { ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 2) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2351814
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            ToLua.Push(L, LuaMethodCache.CallMethod("FindAll", obj, new object[] { ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 2) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2351B18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("FindIndex", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 4) }));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("FindIndex", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 3) }));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("FindIndex", obj, new object[] { ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 2) }));
                return 1;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.FindIndex", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23524D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            ToLua.Push(L, LuaMethodCache.CallSingleMethod("FindLast", obj, new object[] { ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 2) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23527D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLastIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("FindLastIndex", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.CheckObject(L, 4, typeof(Predicate<>).MakeGenericType(element)) }));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("FindLastIndex", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckObject(L, 3, typeof(Predicate<>).MakeGenericType(element)) }));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("FindLastIndex", obj, new object[] { ToLua.CheckObject(L, 2, typeof(Predicate<>).MakeGenericType(element)) }));
                return 1;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.FindLastIndex", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2353248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForEach(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaMethodCache.CallSingleMethod("ForEach", obj, new object[] { ToLua.CheckDelegate(typeof(Action<>).MakeGenericType(element), L, 2) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2353534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            ToLua.Push(L, (IEnumerator)LuaMethodCache.CallSingleMethod("GetEnumerator", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23537A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            ToLua.PushObject(L, LuaMethodCache.CallSingleMethod("GetRange", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2353AB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("IndexOf", obj, new object[] { ToLua.CheckVarObject(L, 2, element), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4) }));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("IndexOf", obj, new object[] { ToLua.CheckVarObject(L, 2, element), (int)LuaDLL.luaL_checknumber(L, 3) }));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("IndexOf", obj, new object[] { ToLua.CheckVarObject(L, 2, element) }));
                return 1;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.IndexOf", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2354214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaMethodCache.CallSingleMethod("Insert", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckVarObject(L, 3, element) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x235450C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaMethodCache.CallSingleMethod("InsertRange", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckObject(L, 3, typeof(IEnumerable<>).MakeGenericType(element)) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23548E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("LastIndexOf", obj, new object[] { ToLua.CheckVarObject(L, 2, element), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4) }));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("LastIndexOf", obj, new object[] { ToLua.CheckVarObject(L, 2, element), (int)LuaDLL.luaL_checknumber(L, 3) }));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallMethod("LastIndexOf", obj, new object[] { ToLua.CheckVarObject(L, 2, element) }));
                return 1;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.LastIndexOf", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x235503C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallSingleMethod("Remove", obj, new object[] { ToLua.CheckVarObject(L, 2, element) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23552F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallSingleMethod("RemoveAll", obj, new object[] { ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 2) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2355654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            LuaMethodCache.CallSingleMethod("RemoveAt", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23558D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            LuaMethodCache.CallSingleMethod("RemoveRange", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2355BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 3)
            {
                LuaMethodCache.CallMethod("Reverse", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3) });
                return 0;
            }
            if (count == 1)
            {
                LuaMethodCache.CallMethod("Reverse", obj, Array.Empty<object>());
                return 0;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.LastIndexOf", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x235602C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            if (count == 4)
            {
                LuaMethodCache.CallMethod("Sort", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.CheckObject(L, 4, typeof(IComparer<>).MakeGenericType(element)) });
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes(L, 2, typeof(Comparison<>).MakeGenericType(element)))
            {
                LuaMethodCache.CallMethod("Sort", obj, new object[] { ToLua.ToObject(L, 2) });
                return 0;
            }
            if (count == 1)
            {
                LuaMethodCache.CallMethod("Sort", obj, Array.Empty<object>());
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes(L, 2, typeof(IComparer<>).MakeGenericType(element)))
            {
                LuaMethodCache.CallMethod("Sort", obj, new object[] { ToLua.ToObject(L, 2) });
                return 0;
            }
            return LuaDLL.luaL_throw(L, string.Format("invalid arguments to method: List<{0}>.LastIndexOf", LuaMisc.GetTypeName(element)));
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23569DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            ToLua.Push(L, (Array)LuaMethodCache.CallSingleMethod("ToArray", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2356C84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimExcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            LuaMethodCache.CallSingleMethod("TrimExcess", obj, Array.Empty<object>());
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2356ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrueForAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaDLL.lua_pushboolean(L, (bool)LuaMethodCache.CallSingleMethod("TrueForAll", obj, new object[] { ToLua.CheckDelegate(typeof(Predicate<>).MakeGenericType(element), L, 2) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2357230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>));
            ToLua.Push(L, LuaMethodCache.CallSingleMethod("get_Item", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2) }));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23574C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            object obj = ToLua.CheckGenericObject(L, 1, typeof(List<>), out Type element);
            LuaMethodCache.CallSingleMethod("set_Item", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckObject(L, 3, element) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23577BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Capacity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, (int)LuaMethodCache.CallSingleMethod("get_Capacity", obj, Array.Empty<object>()));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x2357A3C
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

    // RVA: 0x2357CBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Capacity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaMethodCache.CallSingleMethod("set_Capacity", obj, new object[] { (int)LuaDLL.luaL_checknumber(L, 2) });
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x23588F4
    public System_Collections_Generic_ListWrap() { }
}
