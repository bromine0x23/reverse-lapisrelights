using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_List_Oz_Framework_NetworkModule_SerListWrap
{
    // RVA: 0x2895370
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(List<Oz.Framework.NetworkModule.SerList>), typeof(object), "List_Oz_Framework_NetworkModule_SerList");
        L.RegFunction(".geti", get_Item);
        L.RegFunction("get_Item", get_Item);
        L.RegFunction(".seti", set_Item);
        L.RegFunction("set_Item", set_Item);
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
        L.RegFunction("New", _CreateSystem_Collections_Generic_List_Oz_Framework_NetworkModule_SerList);
        L.RegVar("this", _this, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Capacity", get_Capacity, set_Capacity);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x288E254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_List_Oz_Framework_NetworkModule_SerList(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            List<Oz.Framework.NetworkModule.SerList> obj;
            if (count == 0) obj = new List<Oz.Framework.NetworkModule.SerList>();
            else if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
                obj = new List<Oz.Framework.NetworkModule.SerList>((int)LuaDLL.lua_tonumber(L, 1));
            else if (count == 1 && TypeChecker.CheckTypes<IEnumerable<Oz.Framework.NetworkModule.SerList>>(L, 1))
                obj = new List<Oz.Framework.NetworkModule.SerList>((IEnumerable<Oz.Framework.NetworkModule.SerList>)ToLua.ToObject(L, 1));
            else return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.New");
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288E610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288E848
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288EAD0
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

    // RVA: 0x288EC58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288EE90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288F118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
            obj.Add(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288F358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (IEnumerable<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject<IEnumerable<Oz.Framework.NetworkModule.SerList>>(L, 2);
            obj.AddRange(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288F590
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AsReadOnly(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            ToLua.PushObject(L, obj.AsReadOnly());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288F774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                var arg3 = (IComparer<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject<IComparer<Oz.Framework.NetworkModule.SerList>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3));
                return 1;
            }
            if (count == 5)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 4);
                var arg5 = (IComparer<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject<IComparer<Oz.Framework.NetworkModule.SerList>>(L, 5);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.BinarySearch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x288FE48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2890014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Contains(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2890290
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = ToLua.CheckObjectArray<Oz.Framework.NetworkModule.SerList>(L, 2);
                obj.CopyTo(arg2);
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = ToLua.CheckObjectArray<Oz.Framework.NetworkModule.SerList>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.CopyTo(arg2, arg3);
                return 0;
            }
            if (count == 5)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = ToLua.CheckObjectArray<Oz.Framework.NetworkModule.SerList>(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                var arg5 = (int)LuaDLL.luaL_checknumber(L, 5);
                obj.CopyTo(arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.CopyTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28907B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Exists(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Exists(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2890A14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
            ToLua.PushObject(L, obj.Find(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2890C50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
            ToLua.PushSealed(L, obj.FindAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2890E94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.FindIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2891474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
            ToLua.PushObject(L, obj.FindLast(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28916B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLastIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.FindLastIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2891C90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForEach(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Action<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Action<Oz.Framework.NetworkModule.SerList>>(L, 2);
            obj.ForEach(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2891EB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            ToLua.Push(L, obj.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28920C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushSealed(L, obj.GetRange(arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2892324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2892950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 3);
            obj.Insert(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2892BD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (IEnumerable<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject<IEnumerable<Oz.Framework.NetworkModule.SerList>>(L, 3);
            obj.InsertRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2892E58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2893484
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Oz.Framework.NetworkModule.SerList)ToLua.CheckObject<Oz.Framework.NetworkModule.SerList>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Remove(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2893700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
            LuaDLL.lua_pushinteger(L, obj.RemoveAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2893960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveAt(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2893B78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.RemoveRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2893DB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                obj.Reverse();
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.Reverse(arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.Reverse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2894130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                obj.Sort();
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<IComparer<Oz.Framework.NetworkModule.SerList>>(L, 2))
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (IComparer<Oz.Framework.NetworkModule.SerList>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Comparison<Oz.Framework.NetworkModule.SerList>>(L, 2))
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (Comparison<Oz.Framework.NetworkModule.SerList>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (IComparer<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject<IComparer<Oz.Framework.NetworkModule.SerList>>(L, 4);
                obj.Sort(arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerList>.Sort");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28947E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            ToLua.Push(L, obj.ToArray());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28949C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimExcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            obj.TrimExcess();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2894B94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrueForAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerList>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerList>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerList>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerList>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.TrueForAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2894DF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<Oz.Framework.NetworkModule.SerList>)o).Capacity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x2894FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<Oz.Framework.NetworkModule.SerList>)o).Count);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x2895194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((List<Oz.Framework.NetworkModule.SerList>)o).Capacity = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x2895DE4
    public System_Collections_Generic_List_Oz_Framework_NetworkModule_SerListWrap()
    {
    }
}
