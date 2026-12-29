using System;
using LuaInterface;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;

public class CodeStage_AntiCheat_ObscuredTypes_ObscuredStringWrap
{
    // RVA: 0x2107058
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ObscuredString), null, null);
        L.RegFunction("Encrypt", Encrypt);
        L.RegFunction("Decrypt", Decrypt);
        L.RegFunction("FromEncrypted", FromEncrypted);
        L.RegFunction("GenerateKey", GenerateKey);
        L.RegFunction("GetEncrypted", GetEncrypted);
        L.RegFunction("SetEncrypted", SetEncrypted);
        L.RegFunction("GetDecrypted", GetDecrypted);
        L.RegFunction("RandomizeCryptoKey", RandomizeCryptoKey);
        L.RegFunction(".geti", get_Item);
        L.RegFunction("get_Item", get_Item);
        L.RegFunction("Substring", Substring);
        L.RegFunction("StartsWith", StartsWith);
        L.RegFunction("EndsWith", EndsWith);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("ToString", ToString);
        L.RegFunction("Equals", Equals);
        L.RegFunction("CompareTo", CompareTo);
        L.RegVar("this", _this, null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Length", get_Length, null);
        L.EndClass();
    }

    // RVA: 0x2103B08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            LuaDLL.lua_pushnumber(L, target[(int)LuaDLL.luaL_checknumber(L, 2)]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2103D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _this(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushvalue(L, 1);
            LuaDLL.tolua_bindthis(L, _get_this, null);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2103E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Encrypt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string, string>(L, 1))
            {
                ToLua.Push(L, ObscuredString.Encrypt(ToLua.ToString(L, 1), ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string, char[]>(L, 1))
            {
                ToLua.Push(L, ObscuredString.Encrypt(ToLua.ToString(L, 1), ToLua.CheckCharBuffer(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<char[], char[]>(L, 1))
            {
                ToLua.Push(L, ObscuredString.Encrypt(ToLua.CheckCharBuffer(L, 1), ToLua.CheckCharBuffer(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.Encrypt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2104214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Decrypt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                LuaDLL.lua_pushstring(L, ObscuredString.Decrypt(ToLua.CheckCharBuffer(L, 1), ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<char[]>(L, 2))
            {
                LuaDLL.lua_pushstring(L, ObscuredString.Decrypt(ToLua.CheckCharBuffer(L, 1), ToLua.CheckCharBuffer(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.Decrypt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2104528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FromEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.PushSealed(L, ObscuredString.FromEncrypted(ToLua.CheckCharBuffer(L, 1), ToLua.CheckCharBuffer(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21046A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateKey(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                ToLua.Push(L, ObscuredString.GenerateKey(ToLua.CheckCharBuffer(L, 1)));
                return 1;
            }
            if (count == 0)
            {
                ToLua.Push(L, ObscuredString.GenerateKey());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.GenerateKey");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21048B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            ToLua.Push(L, target.GetEncrypted(out char[] result));
            ToLua.Push(L, result);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2104A8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            target.SetEncrypted(ToLua.CheckCharBuffer(L, 2), ToLua.CheckCharBuffer(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2104C78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDecrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            ToLua.Push(L, target.GetDecrypted());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2104E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RandomizeCryptoKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            target.RandomizeCryptoKey();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2104FE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            LuaDLL.lua_pushnumber(L, target[(int)LuaDLL.luaL_checknumber(L, 2)]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21051F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (ObscuredString)ToLua.ToObject(L, 1) == (ObscuredString)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21053CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Substring(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushstring(L, target.Substring((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushstring(L, target.Substring((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.Substring");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2105770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartsWith(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushboolean(L, target.StartsWith(ToLua.CheckString(L, 2), (StringComparison)ToLua.CheckObject(L, 3, typeof(StringComparison))));
                return 1;
            }
            if (count == 2)
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushboolean(L, target.StartsWith(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.StartsWith");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2105B54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EndsWith(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushboolean(L, target.EndsWith(ToLua.CheckString(L, 2), (StringComparison)ToLua.CheckObject(L, 3, typeof(StringComparison))));
                return 1;
            }
            if (count == 2)
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushboolean(L, target.EndsWith(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.EndsWith");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2105F38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            LuaDLL.lua_pushinteger(L, target.GetHashCode());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210612C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
            LuaDLL.lua_pushstring(L, target.ToString());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2106320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushboolean(L, target.Equals((ObscuredString)ToLua.CheckObject(L, 2, typeof(ObscuredString)), (StringComparison)ToLua.CheckObject(L, 3, typeof(StringComparison))));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ObscuredString>(L, 2))
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushboolean(L, target.Equals((ObscuredString)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushboolean(L, target.Equals(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.Equals");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2106944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<ObscuredString>(L, 2))
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushinteger(L, target.CompareTo((ObscuredString)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushinteger(L, target.CompareTo(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                ObscuredString target = (ObscuredString)ToLua.CheckObject(L, 1, typeof(ObscuredString));
                LuaDLL.lua_pushinteger(L, target.CompareTo(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredString.CompareTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2106EA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Length(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ObscuredString target = (ObscuredString)obj;
            LuaDLL.lua_pushinteger(L, target.Length);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Length on a nil value"); }
    }

    // RVA: 0x2107648
    public CodeStage_AntiCheat_ObscuredTypes_ObscuredStringWrap() { }
}
