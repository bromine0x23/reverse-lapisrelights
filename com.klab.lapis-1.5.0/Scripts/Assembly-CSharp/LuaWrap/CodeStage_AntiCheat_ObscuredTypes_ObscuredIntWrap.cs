using System;
using LuaInterface;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;

public class CodeStage_AntiCheat_ObscuredTypes_ObscuredIntWrap
{
    // RVA: 0x21036D0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ObscuredInt), null, null);
        L.RegFunction("Encrypt", Encrypt);
        L.RegFunction("Decrypt", Decrypt);
        L.RegFunction("FromEncrypted", FromEncrypted);
        L.RegFunction("GenerateKey", GenerateKey);
        L.RegFunction("GetEncrypted", GetEncrypted);
        L.RegFunction("SetEncrypted", SetEncrypted);
        L.RegFunction("GetDecrypted", GetDecrypted);
        L.RegFunction("RandomizeCryptoKey", RandomizeCryptoKey);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("ToString", ToString);
        L.RegFunction("Equals", Equals);
        L.RegFunction("CompareTo", CompareTo);
        L.RegFunction("New", _CreateCodeStage_AntiCheat_ObscuredTypes_ObscuredInt);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x2101238
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateCodeStage_AntiCheat_ObscuredTypes_ObscuredInt(IntPtr L)
    {
        ToLua.PushValue(L, new ObscuredInt());
        return 1;
    }

    // RVA: 0x21012D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Encrypt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushinteger(L, ObscuredInt.Encrypt((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210147C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Decrypt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushinteger(L, ObscuredInt.Decrypt((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2101624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FromEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.PushValue(L, ObscuredInt.FromEncrypted((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21017E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, ObscuredInt.GenerateKey());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210194C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
            LuaDLL.lua_pushinteger(L, target.GetEncrypted(out int result));
            LuaDLL.lua_pushinteger(L, result);
            ToLua.SetBack(L, 1, target);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2101BAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
            target.SetEncrypted((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2101E14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDecrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
            LuaDLL.lua_pushinteger(L, target.GetDecrypted());
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2102054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RandomizeCryptoKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
            target.RandomizeCryptoKey();
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2102258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
            LuaDLL.lua_pushinteger(L, target.GetHashCode());
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2102498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushstring(L, target.ToString(ToLua.CheckString(L, 2), (IFormatProvider)ToLua.CheckObject<IFormatProvider>(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushstring(L, target.ToString(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushstring(L, target.ToString());
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<IFormatProvider>(L, 2))
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushstring(L, target.ToString((IFormatProvider)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredInt.ToString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2102B80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<ObscuredInt>(L, 2))
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushboolean(L, target.Equals(StackTraits<ObscuredInt>.To(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushboolean(L, target.Equals(ToLua.ToVarObject(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredInt.Equals");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2103060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushinteger(L, target.CompareTo((int)LuaDLL.lua_tonumber(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ObscuredInt>(L, 2))
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushinteger(L, target.CompareTo(StackTraits<ObscuredInt>.To(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                ObscuredInt target = (ObscuredInt)ToLua.CheckObject(L, 1, typeof(ObscuredInt));
                LuaDLL.lua_pushinteger(L, target.CompareTo(ToLua.ToVarObject(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredInt.CompareTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2103B00
    public CodeStage_AntiCheat_ObscuredTypes_ObscuredIntWrap() { }
}
