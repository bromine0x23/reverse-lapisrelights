using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_List_UnityEngine_GameObjectWrap
{
    // RVA: 0x28AC5E0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(List<UnityEngine.GameObject>), typeof(object), "List_UnityEngine_GameObject");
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
        L.RegFunction("New", _CreateSystem_Collections_Generic_List_UnityEngine_GameObject);
        L.RegVar("this", _this, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Capacity", get_Capacity, set_Capacity);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x28A551C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_List_UnityEngine_GameObject(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            List<UnityEngine.GameObject> obj;
            if (count == 0) obj = new List<UnityEngine.GameObject>();
            else if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
                obj = new List<UnityEngine.GameObject>((int)LuaDLL.lua_tonumber(L, 1));
            else if (count == 1 && TypeChecker.CheckTypes<IEnumerable<UnityEngine.GameObject>>(L, 1))
                obj = new List<UnityEngine.GameObject>((IEnumerable<UnityEngine.GameObject>)ToLua.ToObject(L, 1));
            else return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Collections.Generic.List<UnityEngine.GameObject>.New");
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A58D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushSealed(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A5B18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (UnityEngine.GameObject)ToLua.CheckObject(L, 3, typeof(UnityEngine.GameObject));
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A5D98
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

    // RVA: 0x28A5F20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushSealed(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A6160
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (UnityEngine.GameObject)ToLua.CheckObject(L, 3, typeof(UnityEngine.GameObject));
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A63E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
            obj.Add(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A6618
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (IEnumerable<UnityEngine.GameObject>)ToLua.CheckObject<IEnumerable<UnityEngine.GameObject>>(L, 2);
            obj.AddRange(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A6850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AsReadOnly(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            ToLua.PushObject(L, obj.AsReadOnly());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A6A34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                var arg3 = (IComparer<UnityEngine.GameObject>)ToLua.CheckObject<IComparer<UnityEngine.GameObject>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3));
                return 1;
            }
            if (count == 5)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (UnityEngine.GameObject)ToLua.CheckObject(L, 4, typeof(UnityEngine.GameObject));
                var arg5 = (IComparer<UnityEngine.GameObject>)ToLua.CheckObject<IComparer<UnityEngine.GameObject>>(L, 5);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.BinarySearch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A70F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A72BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
            LuaDLL.lua_pushboolean(L, obj.Contains(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A7530
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = ToLua.CheckObjectArray<UnityEngine.GameObject>(L, 2);
                obj.CopyTo(arg2);
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = ToLua.CheckObjectArray<UnityEngine.GameObject>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.CopyTo(arg2, arg3);
                return 0;
            }
            if (count == 5)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = ToLua.CheckObjectArray<UnityEngine.GameObject>(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                var arg5 = (int)LuaDLL.luaL_checknumber(L, 5);
                obj.CopyTo(arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.CopyTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A7A54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Exists(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Exists(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A7CB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
            ToLua.PushSealed(L, obj.Find(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A7EF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
            ToLua.PushSealed(L, obj.FindAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A813C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.FindIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A871C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
            ToLua.PushSealed(L, obj.FindLast(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A8960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLastIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.FindLastIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A8F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForEach(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (Action<UnityEngine.GameObject>)ToLua.CheckDelegate<Action<UnityEngine.GameObject>>(L, 2);
            obj.ForEach(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A9164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            ToLua.Push(L, obj.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A9374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushSealed(L, obj.GetRange(arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A95D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A9BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (UnityEngine.GameObject)ToLua.CheckObject(L, 3, typeof(UnityEngine.GameObject));
            obj.Insert(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28A9E68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (IEnumerable<UnityEngine.GameObject>)ToLua.CheckObject<IEnumerable<UnityEngine.GameObject>>(L, 3);
            obj.InsertRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AA0E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AA6FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (UnityEngine.GameObject)ToLua.CheckObject(L, 2, typeof(UnityEngine.GameObject));
            LuaDLL.lua_pushboolean(L, obj.Remove(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AA970
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
            LuaDLL.lua_pushinteger(L, obj.RemoveAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AABD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveAt(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AADE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.RemoveRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AB028
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                obj.Reverse();
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.Reverse(arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.Reverse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AB3A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                obj.Sort();
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<IComparer<UnityEngine.GameObject>>(L, 2))
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (IComparer<UnityEngine.GameObject>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Comparison<UnityEngine.GameObject>>(L, 2))
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (Comparison<UnityEngine.GameObject>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (IComparer<UnityEngine.GameObject>)ToLua.CheckObject<IComparer<UnityEngine.GameObject>>(L, 4);
                obj.Sort(arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.GameObject>.Sort");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28ABA54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            ToLua.Push(L, obj.ToArray());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28ABC38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimExcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            obj.TrimExcess();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28ABE04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrueForAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.GameObject>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.GameObject>));
            var arg2 = (Predicate<UnityEngine.GameObject>)ToLua.CheckDelegate<Predicate<UnityEngine.GameObject>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.TrueForAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x28AC064
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<UnityEngine.GameObject>)o).Capacity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x28AC240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<UnityEngine.GameObject>)o).Count);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x28AC404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((List<UnityEngine.GameObject>)o).Capacity = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x28AD054
    public System_Collections_Generic_List_UnityEngine_GameObjectWrap()
    {
    }
}
