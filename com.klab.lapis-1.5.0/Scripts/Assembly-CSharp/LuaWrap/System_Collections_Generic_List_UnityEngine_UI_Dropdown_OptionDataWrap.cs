using System;
using System.Collections.Generic;
using LuaInterface;

public class System_Collections_Generic_List_UnityEngine_UI_Dropdown_OptionDataWrap
{
    // RVA: 0x2927960
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(List<UnityEngine.UI.Dropdown.OptionData>), typeof(object), "List_UnityEngine_UI_Dropdown_OptionData");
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
        L.RegFunction("New", _CreateSystem_Collections_Generic_List_UnityEngine_UI_Dropdown_OptionData);
        L.RegVar("this", _this, null);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Capacity", get_Capacity, set_Capacity);
        L.RegVar("Count", get_Count, null);
        L.EndClass();
    }

    // RVA: 0x2920844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Collections_Generic_List_UnityEngine_UI_Dropdown_OptionData(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            List<UnityEngine.UI.Dropdown.OptionData> obj;
            if (count == 0) obj = new List<UnityEngine.UI.Dropdown.OptionData>();
            else if (count == 1 && TypeChecker.CheckTypes<int>(L, 1))
                obj = new List<UnityEngine.UI.Dropdown.OptionData>((int)LuaDLL.lua_tonumber(L, 1));
            else if (count == 1 && TypeChecker.CheckTypes<IEnumerable<UnityEngine.UI.Dropdown.OptionData>>(L, 1))
                obj = new List<UnityEngine.UI.Dropdown.OptionData>((IEnumerable<UnityEngine.UI.Dropdown.OptionData>)ToLua.ToObject(L, 1));
            else return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.New");
            ToLua.PushSealed(L, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2920C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2920E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x29210C0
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

    // RVA: 0x2921248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            ToLua.PushObject(L, obj[arg2]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2921480
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 3);
            obj[arg2] = arg3;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2921708
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Add(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
            obj.Add(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2921948
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (IEnumerable<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject<IEnumerable<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            obj.AddRange(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2921B80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AsReadOnly(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            ToLua.PushObject(L, obj.AsReadOnly());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2921D64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                var arg3 = (IComparer<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject<IComparer<UnityEngine.UI.Dropdown.OptionData>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3));
                return 1;
            }
            if (count == 5)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 4);
                var arg5 = (IComparer<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject<IComparer<UnityEngine.UI.Dropdown.OptionData>>(L, 5);
                LuaDLL.lua_pushinteger(L, obj.BinarySearch(arg2, arg3, arg4, arg5));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.BinarySearch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2922438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            obj.Clear();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2922604
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Contains(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2922880
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = ToLua.CheckObjectArray<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                obj.CopyTo(arg2);
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = ToLua.CheckObjectArray<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.CopyTo(arg2, arg3);
                return 0;
            }
            if (count == 5)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = ToLua.CheckObjectArray<UnityEngine.UI.Dropdown.OptionData>(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                var arg5 = (int)LuaDLL.luaL_checknumber(L, 5);
                obj.CopyTo(arg2, arg3, arg4, arg5);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.CopyTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2922DA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Exists(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Exists(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2923004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            ToLua.PushObject(L, obj.Find(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2923240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            ToLua.PushSealed(L, obj.FindAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2923484
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.FindIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2923A64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLast(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            ToLua.PushObject(L, obj.FindLast(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2923CA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FindLastIndex(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 3);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 4);
                LuaDLL.lua_pushinteger(L, obj.FindLastIndex(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.FindLastIndex");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2924280
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForEach(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (Action<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Action<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            obj.ForEach(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x29244A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            ToLua.Push(L, obj.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x29246B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            ToLua.PushSealed(L, obj.GetRange(arg2, arg3));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2924914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.IndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2924F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 3);
            obj.Insert(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x29251C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (IEnumerable<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject<IEnumerable<UnityEngine.UI.Dropdown.OptionData>>(L, 3);
            obj.InsertRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2925448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2));
                return 1;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3));
                return 1;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (int)LuaDLL.luaL_checknumber(L, 4);
                LuaDLL.lua_pushinteger(L, obj.LastIndexOf(arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2925A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (UnityEngine.UI.Dropdown.OptionData)ToLua.CheckObject<UnityEngine.UI.Dropdown.OptionData>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Remove(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2925CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            LuaDLL.lua_pushinteger(L, obj.RemoveAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2925F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveAt(arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2926168
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveRange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
            var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.RemoveRange(arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x29263A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                obj.Reverse();
                return 0;
            }
            if (count == 3)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.Reverse(arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.Reverse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2926720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                obj.Sort();
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<IComparer<UnityEngine.UI.Dropdown.OptionData>>(L, 2))
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (IComparer<UnityEngine.UI.Dropdown.OptionData>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Comparison<UnityEngine.UI.Dropdown.OptionData>>(L, 2))
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (Comparison<UnityEngine.UI.Dropdown.OptionData>)ToLua.ToObject(L, 2);
                obj.Sort(arg2);
                return 0;
            }
            if (count == 4)
            {
                var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
                var arg2 = (int)LuaDLL.luaL_checknumber(L, 2);
                var arg3 = (int)LuaDLL.luaL_checknumber(L, 3);
                var arg4 = (IComparer<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject<IComparer<UnityEngine.UI.Dropdown.OptionData>>(L, 4);
                obj.Sort(arg2, arg3, arg4);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Collections.Generic.List<UnityEngine.UI.Dropdown.OptionData>.Sort");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2926DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            ToLua.Push(L, obj.ToArray());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2926FB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimExcess(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            obj.TrimExcess();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2927184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrueForAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var obj = (List<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckObject(L, 1, typeof(List<UnityEngine.UI.Dropdown.OptionData>));
            var arg2 = (Predicate<UnityEngine.UI.Dropdown.OptionData>)ToLua.CheckDelegate<Predicate<UnityEngine.UI.Dropdown.OptionData>>(L, 2);
            LuaDLL.lua_pushboolean(L, obj.TrueForAll(arg2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x29273E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<UnityEngine.UI.Dropdown.OptionData>)o).Capacity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x29275C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Count(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((List<UnityEngine.UI.Dropdown.OptionData>)o).Count);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Count on a nil value"); }
    }

    // RVA: 0x2927784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Capacity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((List<UnityEngine.UI.Dropdown.OptionData>)o).Capacity = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Capacity on a nil value"); }
    }

    // RVA: 0x29283D4
    public System_Collections_Generic_List_UnityEngine_UI_Dropdown_OptionDataWrap()
    {
    }
}
