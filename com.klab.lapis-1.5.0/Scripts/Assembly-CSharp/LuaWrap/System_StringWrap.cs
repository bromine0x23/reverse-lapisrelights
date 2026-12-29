using System;
using LuaInterface;
using System.Globalization;
using System.Text;

public class System_StringWrap
{
    // RVA: 0x1E8184C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(string), typeof(object), null);
        L.RegFunction("Equals", Equals);
        L.RegFunction("Clone", Clone);
        L.RegFunction("GetTypeCode", GetTypeCode);
        L.RegFunction("CopyTo", CopyTo);
        L.RegFunction("ToCharArray", ToCharArray);
        L.RegFunction("Split", Split);
        L.RegFunction("Substring", Substring);
        L.RegFunction("Trim", Trim);
        L.RegFunction("TrimStart", TrimStart);
        L.RegFunction("TrimEnd", TrimEnd);
        L.RegFunction("Compare", Compare);
        L.RegFunction("CompareTo", CompareTo);
        L.RegFunction("CompareOrdinal", CompareOrdinal);
        L.RegFunction("EndsWith", EndsWith);
        L.RegFunction("IndexOfAny", IndexOfAny);
        L.RegFunction("IndexOf", IndexOf);
        L.RegFunction("LastIndexOf", LastIndexOf);
        L.RegFunction("LastIndexOfAny", LastIndexOfAny);
        L.RegFunction("Contains", Contains);
        L.RegFunction("IsNullOrEmpty", IsNullOrEmpty);
        L.RegFunction("Normalize", Normalize);
        L.RegFunction("IsNormalized", IsNormalized);
        L.RegFunction("Remove", Remove);
        L.RegFunction("PadLeft", PadLeft);
        L.RegFunction("PadRight", PadRight);
        L.RegFunction("StartsWith", StartsWith);
        L.RegFunction("Replace", Replace);
        L.RegFunction("ToLower", ToLower);
        L.RegFunction("ToLowerInvariant", ToLowerInvariant);
        L.RegFunction("ToUpper", ToUpper);
        L.RegFunction("ToUpperInvariant", ToUpperInvariant);
        L.RegFunction("ToString", ToString);
        L.RegFunction("Format", Format);
        L.RegFunction("Copy", Copy);
        L.RegFunction("Concat", Concat);
        L.RegFunction("Insert", Insert);
        L.RegFunction("Intern", Intern);
        L.RegFunction("IsInterned", IsInterned);
        L.RegFunction("Join", Join);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("New", _CreateSystem_String);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Empty", get_Empty, null);
        L.RegVar("Length", get_Length, null);
        L.EndClass();
    }

    // RVA: 0x1E75FB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_String(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_type(L, 1) == LuaTypes.LUA_TSTRING)
            {
                ToLua.PushSealed(L, LuaDLL.lua_tostring(L, 1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to string's ctor method");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E76190
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.Equals(ToLua.CheckString(L, 2), (StringComparison)ToLua.CheckObject(L, 3, typeof(StringComparison))));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.Equals(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.Equals(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Equals");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E76708
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            ToLua.Push(L, value.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E768C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTypeCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            ToLua.Push(L, value.GetTypeCode());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E76A9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            value.CopyTo((int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckCharBuffer(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E76CF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToCharArray(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                ToLua.Push(L, value.ToCharArray((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 1)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                ToLua.Push(L, value.ToCharArray());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.ToCharArray");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E77050
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Split(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<string, string[], int, StringSplitOptions>(L, 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                ToLua.Push(L, value.Split(ToLua.ToStringArray(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (StringSplitOptions)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, char[], StringSplitOptions>(L, 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                ToLua.Push(L, value.Split(ToLua.CheckCharBuffer(L, 2), (StringSplitOptions)ToLua.ToObject(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, char[], int, StringSplitOptions>(L, 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                ToLua.Push(L, value.Split(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (StringSplitOptions)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, char[], int>(L, 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                ToLua.Push(L, value.Split(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, string[], StringSplitOptions>(L, 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                ToLua.Push(L, value.Split(ToLua.ToStringArray(L, 2), (StringSplitOptions)ToLua.ToObject(L, 3)));
                return 1;
            }
            if (TypeChecker.CheckTypes<string>(L, 1) && TypeChecker.CheckParamsType<char>(L, 2, count - 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                ToLua.Push(L, value.Split(ToLua.ToParamsChar(L, 2, count - 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Split");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E77958
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Substring(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Substring((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Substring((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Substring");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E77CFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Trim(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<string>(L, 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                LuaDLL.lua_pushstring(L, value.Trim());
                return 1;
            }
            if (TypeChecker.CheckTypes<string>(L, 1) && TypeChecker.CheckParamsType<char>(L, 2, count - 1))
            {
                string value = (string)ToLua.ToObject(L, 1);
                LuaDLL.lua_pushstring(L, value.Trim(ToLua.ToParamsChar(L, 2, count - 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Trim");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E78088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimStart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            LuaDLL.lua_pushstring(L, value.TrimStart(ToLua.CheckParamsChar(L, 2, count - 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E78298
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TrimEnd(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            LuaDLL.lua_pushstring(L, value.TrimEnd(ToLua.CheckParamsChar(L, 2, count - 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E784A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Compare(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<StringComparison>(L, 6))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (StringComparison)ToLua.ToObject(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<CultureInfo, CompareOptions>(L, 3))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), (CultureInfo)ToLua.ToObject(L, 3), (CompareOptions)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<StringComparison>(L, 3))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), (StringComparison)ToLua.ToObject(L, 3)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<CultureInfo, CompareOptions>(L, 6))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (CultureInfo)ToLua.ToObject(L, 6), (CompareOptions)ToLua.ToObject(L, 7)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<bool>(L, 6))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<bool, CultureInfo>(L, 3))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), LuaDLL.lua_toboolean(L, 3), (CultureInfo)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<bool, CultureInfo>(L, 6))
            {
                LuaDLL.lua_pushinteger(L, string.Compare(ToLua.CheckString(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), LuaDLL.lua_toboolean(L, 6), (CultureInfo)ToLua.ToObject(L, 7)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Compare");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E792E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.CompareTo(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.CompareTo(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.CompareTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E796E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareOrdinal(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, string.CompareOrdinal(ToLua.CheckString(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, string.CompareOrdinal(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.CompareOrdinal");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E799D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EndsWith(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.EndsWith(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3), (CultureInfo)ToLua.CheckObject<CultureInfo>(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.EndsWith(ToLua.CheckString(L, 2), (StringComparison)ToLua.CheckObject(L, 3, typeof(StringComparison))));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.EndsWith(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.EndsWith");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E79F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOfAny(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOfAny(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOfAny(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOfAny(ToLua.CheckCharBuffer(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.IndexOfAny");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7A438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<char>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf((char)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, int, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf(ToLua.CheckString(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (StringComparison)ToLua.CheckObject(L, 5, typeof(StringComparison))));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, int, StringComparison>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (StringComparison)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<char, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf((char)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<char, int, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf((char)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, StringComparison>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.IndexOf(ToLua.ToString(L, 2), (StringComparison)ToLua.ToObject(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7B314
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<char>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf((char)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, int, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf(ToLua.CheckString(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (StringComparison)ToLua.CheckObject(L, 5, typeof(StringComparison))));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, int, StringComparison>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (StringComparison)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<char, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf((char)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<char, int, int>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf((char)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, StringComparison>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOf(ToLua.ToString(L, 2), (StringComparison)ToLua.ToObject(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7C1F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOfAny(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOfAny(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOfAny(ToLua.CheckCharBuffer(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushinteger(L, value.LastIndexOfAny(ToLua.CheckCharBuffer(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.LastIndexOfAny");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7C6D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            LuaDLL.lua_pushboolean(L, value.Contains(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7C8E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsNullOrEmpty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, string.IsNullOrEmpty(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7CA64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Normalize(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Normalize((NormalizationForm)ToLua.CheckObject(L, 2, typeof(NormalizationForm))));
                return 1;
            }
            if (count == 1)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Normalize());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Normalize");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7CE04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsNormalized(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.IsNormalized((NormalizationForm)ToLua.CheckObject(L, 2, typeof(NormalizationForm))));
                return 1;
            }
            if (count == 1)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.IsNormalized());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.IsNormalized");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7D1A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Remove(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Remove((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Remove((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Remove");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7D548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PadLeft(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.PadLeft((int)LuaDLL.luaL_checknumber(L, 2), (char)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.PadLeft((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.PadLeft");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7D8F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PadRight(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.PadRight((int)LuaDLL.luaL_checknumber(L, 2), (char)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.PadRight((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.PadRight");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7DCA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartsWith(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.StartsWith(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3), (CultureInfo)ToLua.CheckObject<CultureInfo>(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.StartsWith(ToLua.CheckString(L, 2), (StringComparison)ToLua.CheckObject(L, 3, typeof(StringComparison))));
                return 1;
            }
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushboolean(L, value.StartsWith(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.StartsWith");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7E21C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Replace(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<string, string>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Replace(ToLua.ToString(L, 2), ToLua.ToString(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<char, char>(L, 2))
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.Replace((char)LuaDLL.lua_tonumber(L, 2), (char)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Replace");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7E650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToLower(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.ToLower((CultureInfo)ToLua.CheckObject<CultureInfo>(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.ToLower());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.ToLower");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7E9F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToLowerInvariant(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            LuaDLL.lua_pushstring(L, value.ToLowerInvariant());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7EBD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToUpper(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.ToUpper((CultureInfo)ToLua.CheckObject<CultureInfo>(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.ToUpper());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.ToUpper");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7EF74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToUpperInvariant(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            LuaDLL.lua_pushstring(L, value.ToUpperInvariant());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7F158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value.ToString((IFormatProvider)ToLua.CheckObject<IFormatProvider>(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                string value = (string)ToLua.CheckObject(L, 1, typeof(string));
                LuaDLL.lua_pushstring(L, value);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.ToString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7F504
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Format(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<string, object, object, object>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Format(ToLua.ToString(L, 1), ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), ToLua.ToVarObject(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, object, object>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Format(ToLua.ToString(L, 1), ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, object>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Format(ToLua.ToString(L, 1), ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (TypeChecker.CheckTypes<IFormatProvider, string>(L, 1) && TypeChecker.CheckParamsType<object>(L, 3, count - 2))
            {
                LuaDLL.lua_pushstring(L, string.Format((IFormatProvider)ToLua.ToObject(L, 1), ToLua.ToString(L, 2), ToLua.ToParamsObject(L, 3, count - 2)));
                return 1;
            }
            if (TypeChecker.CheckTypes<string>(L, 1) && TypeChecker.CheckParamsType<object>(L, 2, count - 1))
            {
                LuaDLL.lua_pushstring(L, string.Format(ToLua.ToString(L, 1), ToLua.ToParamsObject(L, 2, count - 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Format");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7FBF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Copy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushstring(L, string.Copy(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E7FD6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Concat(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1 && TypeChecker.CheckTypes<object>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, string, string>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToString(L, 1), ToLua.ToString(L, 2), ToLua.ToString(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, string, string, string>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToString(L, 1), ToLua.ToString(L, 2), ToLua.ToString(L, 3), ToLua.ToString(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, string>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToString(L, 1), ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<object, object, object>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<object, object, object, object>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), ToLua.ToVarObject(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object, object>(L, 1))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (TypeChecker.CheckParamsType<string>(L, 1, count))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToParamsString(L, 1, count)));
                return 1;
            }
            if (TypeChecker.CheckParamsType<object>(L, 1, count))
            {
                LuaDLL.lua_pushstring(L, string.Concat(ToLua.ToParamsObject(L, 1, count)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Concat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E80818
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            LuaDLL.lua_pushstring(L, value.Insert((int)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckString(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E80A4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Intern(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushstring(L, string.Intern(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E80BC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsInterned(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushstring(L, string.IsInterned(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E80D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Join(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                LuaDLL.lua_pushstring(L, string.Join(ToLua.CheckString(L, 1), ToLua.CheckStringArray(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushstring(L, string.Join(ToLua.CheckString(L, 1), ToLua.CheckStringArray(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.String.Join");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E8101C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            ToLua.Push(L, value.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E811DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string value = (string)ToLua.CheckObject(L, 1, typeof(string));
            LuaDLL.lua_pushinteger(L, value.GetHashCode());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E813D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, ToLua.ToString(L, 1) == ToLua.ToString(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E8156C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Empty(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, string.Empty);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E816A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Length(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((string)obj).Length);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Length on a nil value"); }
    }

    // RVA: 0x1E824A0
    public System_StringWrap() { }
}
