using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_List_Oz_Framework_NetworkModule_SerDistrictWrap
{
    // RVA: 0x236F148
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(List<Oz.Framework.NetworkModule.SerDistrict>), typeof(object), "List_Oz_Framework_NetworkModule_SerDistrict");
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
        L.RegFunction("New", _CreateSystem_Collections_Generic_List_Oz_Framework_NetworkModule_SerDistrict);
        L.RegVar("this", _this, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Capacity", get_Capacity, set_Capacity);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x236802C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_List_Oz_Framework_NetworkModule_SerDistrict(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            List<Oz.Framework.NetworkModule.SerDistrict> obj;
            if (count == 0) obj = new List<Oz.Framework.NetworkModule.SerDistrict>();
            else if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
                obj = new List<Oz.Framework.NetworkModule.SerDistrict>((int)LuaDLL.lua_tonumber(L, 1));
            else if (count == 1 && TypeChecker.CheckTypes<IEnumerable<Oz.Framework.NetworkModule.SerDistrict>>(L, 1))
                obj = new List<Oz.Framework.NetworkModule.SerDistrict>((IEnumerable<Oz.Framework.NetworkModule.SerDistrict>)ToLua.ToObject(L, 1));
            else return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.New");
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23683E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2368620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23688A8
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

    // RVA: 0x2368A30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2368C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2368EF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
            obj.Add(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2369130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (IEnumerable<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject<IEnumerable<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            obj.AddRange(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2369368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AsReadOnly(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            ToLua.PushObject(L, obj.AsReadOnly());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236954C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                var arg3 = (IComparer<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject<IComparer<Oz.Framework.NetworkModule.SerDistrict>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3));
                return 1;
            }
            if (count == 5)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 4);
                var arg5 = (IComparer<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject<IComparer<Oz.Framework.NetworkModule.SerDistrict>>(L, 5);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.BinarySearch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2369C20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2369DEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Contains(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236A068
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = ToLua.CheckObjectArray<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                obj.CopyTo(arg2);
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = ToLua.CheckObjectArray<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.CopyTo(arg2, arg3);
                return 0;
            }
            if (count == 5)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = ToLua.CheckObjectArray<Oz.Framework.NetworkModule.SerDistrict>(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                var arg5 = (int)LuaDLL.luaL_checknumber(L, 5);
                obj.CopyTo(arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.CopyTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236A58C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Exists(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Exists(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236A7EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            ToLua.PushObject(L, obj.Find(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236AA28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            ToLua.PushSealed(L, obj.FindAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236AC6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.FindIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236B24C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            ToLua.PushObject(L, obj.FindLast(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236B488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLastIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.FindLastIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236BA68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForEach(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Action<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Action<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            obj.ForEach(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236BC8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            ToLua.Push(L, obj.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236BE9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushSealed(L, obj.GetRange(arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236C0FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236C728
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 3);
            obj.Insert(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236C9B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (IEnumerable<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject<IEnumerable<Oz.Framework.NetworkModule.SerDistrict>>(L, 3);
            obj.InsertRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236CC30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236D25C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Oz.Framework.NetworkModule.SerDistrict)ToLua.CheckObject<Oz.Framework.NetworkModule.SerDistrict>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Remove(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236D4D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            LuaDLL.lua_pushinteger(L, obj.RemoveAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236D738
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveAt(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236D950
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.RemoveRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236DB90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                obj.Reverse();
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.Reverse(arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.Reverse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236DF08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                obj.Sort();
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<IComparer<Oz.Framework.NetworkModule.SerDistrict>>(L, 2))
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (IComparer<Oz.Framework.NetworkModule.SerDistrict>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Comparison<Oz.Framework.NetworkModule.SerDistrict>>(L, 2))
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (Comparison<Oz.Framework.NetworkModule.SerDistrict>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 4)
            {
                var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (IComparer<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject<IComparer<Oz.Framework.NetworkModule.SerDistrict>>(L, 4);
                obj.Sort(arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<Oz.Framework.NetworkModule.SerDistrict>.Sort");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236E5BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            ToLua.Push(L, obj.ToArray());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236E7A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimExcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            obj.TrimExcess();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236E96C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrueForAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckObject(L, 1, typeof(List<Oz.Framework.NetworkModule.SerDistrict>));
            var arg2 = (Predicate<Oz.Framework.NetworkModule.SerDistrict>)ToLua.CheckDelegate<Predicate<Oz.Framework.NetworkModule.SerDistrict>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.TrueForAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x236EBCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<Oz.Framework.NetworkModule.SerDistrict>)o).Capacity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x236EDA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<Oz.Framework.NetworkModule.SerDistrict>)o).Count);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x236EF6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((List<Oz.Framework.NetworkModule.SerDistrict>)o).Capacity = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x236FBBC
    public System_Collections_Generic_List_Oz_Framework_NetworkModule_SerDistrictWrap()
    {
    }
}
