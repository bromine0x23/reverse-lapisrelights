using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_List_HistoryLine_DataWrap
{
    // RVA: 0x23675B0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(List<HistoryLine.Data>), typeof(object), "List_HistoryLine_Data");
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
        L.RegFunction("New", _CreateSystem_Collections_Generic_List_HistoryLine_Data);
        L.RegVar("this", _this, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Capacity", get_Capacity, set_Capacity);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x2360494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_List_HistoryLine_Data(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            List<HistoryLine.Data> obj;
            if (count == 0) obj = new List<HistoryLine.Data>();
            else if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
                obj = new List<HistoryLine.Data>((int)LuaDLL.lua_tonumber(L, 1));
            else if (count == 1 && TypeChecker.CheckTypes<IEnumerable<HistoryLine.Data>>(L, 1))
                obj = new List<HistoryLine.Data>((IEnumerable<HistoryLine.Data>)ToLua.ToObject(L, 1));
            else return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Collections.Generic.List<HistoryLine.Data>.New");
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2360850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2360A88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2360D10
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

    // RVA: 0x2360E98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23610D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2361358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
            obj.Add(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2361598
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (IEnumerable<HistoryLine.Data>)ToLua.CheckObject<IEnumerable<HistoryLine.Data>>(L, 2);
            obj.AddRange(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23617D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AsReadOnly(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            ToLua.PushObject(L, obj.AsReadOnly());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23619B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                var arg3 = (IComparer<HistoryLine.Data>)ToLua.CheckObject<IComparer<HistoryLine.Data>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3));
                return 1;
            }
            if (count == 5)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 4);
                var arg5 = (IComparer<HistoryLine.Data>)ToLua.CheckObject<IComparer<HistoryLine.Data>>(L, 5);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.BinarySearch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2362088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2362254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Contains(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23624D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = ToLua.CheckObjectArray<HistoryLine.Data>(L, 2);
                obj.CopyTo(arg2);
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = ToLua.CheckObjectArray<HistoryLine.Data>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.CopyTo(arg2, arg3);
                return 0;
            }
            if (count == 5)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = ToLua.CheckObjectArray<HistoryLine.Data>(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                var arg5 = (int)LuaDLL.luaL_checknumber(L, 5);
                obj.CopyTo(arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.CopyTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23629F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Exists(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Exists(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2362C54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
            ToLua.PushObject(L, obj.Find(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2362E90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
            ToLua.PushSealed(L, obj.FindAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23630D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.FindIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23636B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
            ToLua.PushObject(L, obj.FindLast(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23638F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLastIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.FindLastIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2363ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForEach(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (Action<HistoryLine.Data>)ToLua.CheckDelegate<Action<HistoryLine.Data>>(L, 2);
            obj.ForEach(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23640F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            ToLua.Push(L, obj.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2364304
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushSealed(L, obj.GetRange(arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2364564
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2364B90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 3);
            obj.Insert(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2364E18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (IEnumerable<HistoryLine.Data>)ToLua.CheckObject<IEnumerable<HistoryLine.Data>>(L, 3);
            obj.InsertRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2365098
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23656C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (HistoryLine.Data)ToLua.CheckObject<HistoryLine.Data>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Remove(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2365940
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
            LuaDLL.lua_pushinteger(L, obj.RemoveAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2365BA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveAt(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2365DB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.RemoveRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2365FF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                obj.Reverse();
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.Reverse(arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.Reverse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2366370
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                obj.Sort();
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<IComparer<HistoryLine.Data>>(L, 2))
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (IComparer<HistoryLine.Data>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Comparison<HistoryLine.Data>>(L, 2))
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (Comparison<HistoryLine.Data>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 4)
            {
                var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (IComparer<HistoryLine.Data>)ToLua.CheckObject<IComparer<HistoryLine.Data>>(L, 4);
                obj.Sort(arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<HistoryLine.Data>.Sort");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2366A24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            ToLua.Push(L, obj.ToArray());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2366C08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimExcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            obj.TrimExcess();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2366DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrueForAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<HistoryLine.Data>)ToLua.CheckObject(L, 1, typeof(List<HistoryLine.Data>));
            var arg2 = (Predicate<HistoryLine.Data>)ToLua.CheckDelegate<Predicate<HistoryLine.Data>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.TrueForAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2367034
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<HistoryLine.Data>)o).Capacity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x2367210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<HistoryLine.Data>)o).Count);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x23673D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((List<HistoryLine.Data>)o).Capacity = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x2368024
    public System_Collections_Generic_List_HistoryLine_DataWrap()
    {
    }
}
