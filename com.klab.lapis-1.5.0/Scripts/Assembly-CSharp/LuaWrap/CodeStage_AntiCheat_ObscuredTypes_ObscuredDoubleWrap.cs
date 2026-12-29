using System;
using LuaInterface;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;

public class CodeStage_AntiCheat_ObscuredTypes_ObscuredDoubleWrap
{
    // RVA: 0x2100DC0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ObscuredDouble), null, null);
        L.RegFunction("Encrypt", Encrypt);
        L.RegFunction("Decrypt", Decrypt);
        L.RegFunction("MigrateEncrypted", MigrateEncrypted);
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
        L.RegFunction("New", _CreateCodeStage_AntiCheat_ObscuredTypes_ObscuredDouble);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x20FE624
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateCodeStage_AntiCheat_ObscuredTypes_ObscuredDouble(IntPtr L)
    {
        ToLua.PushValue(L, new ObscuredDouble());
        return 1;
    }

    // RVA: 0x20FE6C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Encrypt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.tolua_pushint64(L, ObscuredDouble.Encrypt(LuaDLL.luaL_checknumber(L, 1), LuaDLL.tolua_checkint64(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FE868
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Decrypt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushnumber(L, ObscuredDouble.Decrypt(LuaDLL.tolua_checkint64(L, 1), LuaDLL.tolua_checkint64(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FEA00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MigrateEncrypted(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                LuaDLL.tolua_pushint64(L, ObscuredDouble.MigrateEncrypted(LuaDLL.tolua_checkint64(L, 1), (byte)LuaDLL.luaL_checknumber(L, 2), (byte)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.tolua_pushint64(L, ObscuredDouble.MigrateEncrypted(LuaDLL.tolua_checkint64(L, 1), (byte)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.tolua_pushint64(L, ObscuredDouble.MigrateEncrypted(LuaDLL.tolua_checkint64(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredDouble.MigrateEncrypted");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FECFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FromEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.PushValue(L, ObscuredDouble.FromEncrypted(LuaDLL.tolua_checkint64(L, 1), LuaDLL.tolua_checkint64(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FEEB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.tolua_pushint64(L, ObscuredDouble.GenerateKey());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FF01C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
            LuaDLL.tolua_pushint64(L, target.GetEncrypted(out long result));
            LuaDLL.tolua_pushint64(L, result);
            ToLua.SetBack(L, 1, target);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FF27C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
            target.SetEncrypted(LuaDLL.tolua_checkint64(L, 2), LuaDLL.tolua_checkint64(L, 3));
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FF4E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDecrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
            LuaDLL.lua_pushnumber(L, target.GetDecrypted());
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FF72C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RandomizeCryptoKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
            target.RandomizeCryptoKey();
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FF934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
            LuaDLL.lua_pushinteger(L, target.GetHashCode());
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20FFB78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushstring(L, target.ToString(ToLua.CheckString(L, 2), (IFormatProvider)ToLua.CheckObject<IFormatProvider>(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushstring(L, target.ToString(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushstring(L, target.ToString());
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<IFormatProvider>(L, 2))
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushstring(L, target.ToString((IFormatProvider)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredDouble.ToString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2100260
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<ObscuredDouble>(L, 2))
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushboolean(L, target.Equals(StackTraits<ObscuredDouble>.To(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushboolean(L, target.Equals(ToLua.ToVarObject(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredDouble.Equals");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210074C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareTo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<double>(L, 2))
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushinteger(L, target.CompareTo(LuaDLL.lua_tonumber(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ObscuredDouble>(L, 2))
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushinteger(L, target.CompareTo(StackTraits<ObscuredDouble>.To(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                ObscuredDouble target = (ObscuredDouble)ToLua.CheckObject(L, 1, typeof(ObscuredDouble));
                LuaDLL.lua_pushinteger(L, target.CompareTo(ToLua.ToVarObject(L, 2)));
                ToLua.SetBack(L, 1, target);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredDouble.CompareTo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2101230
    public CodeStage_AntiCheat_ObscuredTypes_ObscuredDoubleWrap() { }
}
