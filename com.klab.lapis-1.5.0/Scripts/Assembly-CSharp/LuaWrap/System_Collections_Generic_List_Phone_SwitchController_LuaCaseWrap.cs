using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_List_Phone_SwitchController_LuaCaseWrap
{
    // RVA: 0x28A4AA0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(List<Phone_SwitchController.LuaCase>), typeof(object), "List_Phone_SwitchController_LuaCase");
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
        L.RegFunction("New", _CreateSystem_Collections_Generic_List_Phone_SwitchController_LuaCase);
        L.RegVar("this", _this, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Capacity", get_Capacity, set_Capacity);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x289D984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_List_Phone_SwitchController_LuaCase(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            List<Phone_SwitchController.LuaCase> obj;
            if (count == 0) obj = new List<Phone_SwitchController.LuaCase>();
            else if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
                obj = new List<Phone_SwitchController.LuaCase>((int)LuaDLL.lua_tonumber(L, 1));
            else if (count == 1 && TypeChecker.CheckTypes<IEnumerable<Phone_SwitchController.LuaCase>>(L, 1))
                obj = new List<Phone_SwitchController.LuaCase>((IEnumerable<Phone_SwitchController.LuaCase>)ToLua.ToObject(L, 1));
            else return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.New");
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289DD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289DF78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289E200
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

    // RVA: 0x289E388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289E5C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289E848
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
            obj.Add(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289EA88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (IEnumerable<Phone_SwitchController.LuaCase>)ToLua.CheckObject<IEnumerable<Phone_SwitchController.LuaCase>>(L, 2);
            obj.AddRange(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289ECC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AsReadOnly(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            ToLua.PushObject(L, obj.AsReadOnly());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289EEA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                var arg3 = (IComparer<Phone_SwitchController.LuaCase>)ToLua.CheckObject<IComparer<Phone_SwitchController.LuaCase>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3));
                return 1;
            }
            if (count == 5)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 4);
                var arg5 = (IComparer<Phone_SwitchController.LuaCase>)ToLua.CheckObject<IComparer<Phone_SwitchController.LuaCase>>(L, 5);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.BinarySearch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289F578
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289F744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Contains(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289F9C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = ToLua.CheckObjectArray<Phone_SwitchController.LuaCase>(L, 2);
                obj.CopyTo(arg2);
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = ToLua.CheckObjectArray<Phone_SwitchController.LuaCase>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.CopyTo(arg2, arg3);
                return 0;
            }
            if (count == 5)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = ToLua.CheckObjectArray<Phone_SwitchController.LuaCase>(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                var arg5 = (int)LuaDLL.luaL_checknumber(L, 5);
                obj.CopyTo(arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.CopyTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x289FEE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Exists(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Exists(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A0144
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
            ToLua.PushObject(L, obj.Find(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A0380
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
            ToLua.PushSealed(L, obj.FindAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A05C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.FindIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A0BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
            ToLua.PushObject(L, obj.FindLast(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A0DE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLastIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.FindLastIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A13C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForEach(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Action<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Action<Phone_SwitchController.LuaCase>>(L, 2);
            obj.ForEach(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A15E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            ToLua.Push(L, obj.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A17F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushSealed(L, obj.GetRange(arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A1A54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A2080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 3);
            obj.Insert(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A2308
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (IEnumerable<Phone_SwitchController.LuaCase>)ToLua.CheckObject<IEnumerable<Phone_SwitchController.LuaCase>>(L, 3);
            obj.InsertRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A2588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A2BB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Phone_SwitchController.LuaCase)ToLua.CheckObject<Phone_SwitchController.LuaCase>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Remove(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A2E30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
            LuaDLL.lua_pushinteger(L, obj.RemoveAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A3090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveAt(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A32A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.RemoveRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A34E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                obj.Reverse();
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.Reverse(arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.Reverse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A3860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                obj.Sort();
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<IComparer<Phone_SwitchController.LuaCase>>(L, 2))
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (IComparer<Phone_SwitchController.LuaCase>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Comparison<Phone_SwitchController.LuaCase>>(L, 2))
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (Comparison<Phone_SwitchController.LuaCase>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 4)
            {
                var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (IComparer<Phone_SwitchController.LuaCase>)ToLua.CheckObject<IComparer<Phone_SwitchController.LuaCase>>(L, 4);
                obj.Sort(arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Phone_SwitchController.LuaCase>.Sort");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A3F14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            ToLua.Push(L, obj.ToArray());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A40F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimExcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            obj.TrimExcess();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A42C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrueForAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Phone_SwitchController.LuaCase>)ToLua.CheckObject(L, 1, typeof(List<Phone_SwitchController.LuaCase>));
            var arg2 = (Predicate<Phone_SwitchController.LuaCase>)ToLua.CheckDelegate<Predicate<Phone_SwitchController.LuaCase>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.TrueForAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A4524
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<Phone_SwitchController.LuaCase>)o).Capacity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x28A4700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<Phone_SwitchController.LuaCase>)o).Count);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x28A48C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((List<Phone_SwitchController.LuaCase>)o).Capacity = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x28A5514
    public System_Collections_Generic_List_Phone_SwitchController_LuaCaseWrap()
    {
    }
}
