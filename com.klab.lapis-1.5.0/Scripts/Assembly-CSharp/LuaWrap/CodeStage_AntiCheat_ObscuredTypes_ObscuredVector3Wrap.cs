using System;
using LuaInterface;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;

public class CodeStage_AntiCheat_ObscuredTypes_ObscuredVector3Wrap
{
    // RVA: 0x210C510
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ObscuredVector3), null, null);
        L.RegFunction(".geti", get_Item);
        L.RegFunction("get_Item", get_Item);
        L.RegFunction(".seti", set_Item);
        L.RegFunction("set_Item", set_Item);
        L.RegFunction("Encrypt", Encrypt);
        L.RegFunction("Decrypt", Decrypt);
        L.RegFunction("FromEncrypted", FromEncrypted);
        L.RegFunction("GenerateKey", GenerateKey);
        L.RegFunction("GetEncrypted", GetEncrypted);
        L.RegFunction("SetEncrypted", SetEncrypted);
        L.RegFunction("GetDecrypted", GetDecrypted);
        L.RegFunction("RandomizeCryptoKey", RandomizeCryptoKey);
        L.RegFunction("Equals", Equals);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("ToString", ToString);
        L.RegFunction("New", _CreateCodeStage_AntiCheat_ObscuredTypes_ObscuredVector3);
        L.RegVar("this", _this, null);
        L.RegFunction("__add", op_Addition);
        L.RegFunction("__sub", op_Subtraction);
        L.RegFunction("__mul", op_Multiply);
        L.RegFunction("__div", op_Division);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__unm", op_UnaryNegation);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("x", get_x, set_x);
        L.RegVar("y", get_y, set_y);
        L.RegVar("z", get_z, set_z);
        L.EndClass();
    }

    // RVA: 0x2107650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateCodeStage_AntiCheat_ObscuredTypes_ObscuredVector3(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.PushValue(L, new ObscuredVector3((float)LuaDLL.luaL_checknumber(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 0)
            {
                ToLua.PushValue(L, new ObscuredVector3());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: CodeStage.AntiCheat.ObscuredTypes.ObscuredVector3.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2107910
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            LuaDLL.lua_pushnumber(L, target[(int)LuaDLL.luaL_checknumber(L, 2)]);
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2107B6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _set_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            target[(int)LuaDLL.luaL_checknumber(L, 2)] = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2107DD8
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

    // RVA: 0x2107F60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            LuaDLL.lua_pushnumber(L, target[(int)LuaDLL.luaL_checknumber(L, 2)]);
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21081BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            target[(int)LuaDLL.luaL_checknumber(L, 2)] = (float)LuaDLL.luaL_checknumber(L, 3);
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2108428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Encrypt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                ToLua.PushValue(L, ObscuredVector3.Encrypt((float)LuaDLL.luaL_checknumber(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.PushValue(L, ObscuredVector3.Encrypt(ToLua.ToVector3(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredVector3.Encrypt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210878C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Decrypt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.Push(L, ObscuredVector3.Decrypt(StackTraits<ObscuredVector3.RawEncryptedVector3>.Check(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21089A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FromEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.PushValue(L, ObscuredVector3.FromEncrypted(StackTraits<ObscuredVector3.RawEncryptedVector3>.Check(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2108BD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, ObscuredVector3.GenerateKey());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2108D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            ToLua.PushValue(L, target.GetEncrypted(out int result));
            LuaDLL.lua_pushinteger(L, result);
            ToLua.SetBack(L, 1, target);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2108FCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEncrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            target.SetEncrypted(StackTraits<ObscuredVector3.RawEncryptedVector3>.Check(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2109278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetDecrypted(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            ToLua.Push(L, target.GetDecrypted());
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2109494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RandomizeCryptoKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            target.RandomizeCryptoKey();
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210969C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Addition(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<ObscuredVector3, ObscuredVector3>(L, 1))
            {
                ToLua.PushValue(L, StackTraits<ObscuredVector3>.To(L, 1) + StackTraits<ObscuredVector3>.To(L, 2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Vector3, ObscuredVector3>(L, 1))
            {
                ToLua.PushValue(L, ToLua.ToVector3(L, 1) + StackTraits<ObscuredVector3>.To(L, 2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ObscuredVector3, Vector3>(L, 1))
            {
                ToLua.PushValue(L, StackTraits<ObscuredVector3>.To(L, 1) + ToLua.ToVector3(L, 2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredVector3.op_Addition");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2109C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Subtraction(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<ObscuredVector3, ObscuredVector3>(L, 1))
            {
                ToLua.PushValue(L, StackTraits<ObscuredVector3>.To(L, 1) - StackTraits<ObscuredVector3>.To(L, 2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Vector3, ObscuredVector3>(L, 1))
            {
                ToLua.PushValue(L, ToLua.ToVector3(L, 1) - StackTraits<ObscuredVector3>.To(L, 2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ObscuredVector3, Vector3>(L, 1))
            {
                ToLua.PushValue(L, StackTraits<ObscuredVector3>.To(L, 1) - ToLua.ToVector3(L, 2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredVector3.op_Subtraction");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210A264
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_UnaryNegation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.PushValue(L, -StackTraits<ObscuredVector3>.Check(L, 1));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210A454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Multiply(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<float, ObscuredVector3>(L, 1))
            {
                ToLua.PushValue(L, (float)LuaDLL.lua_tonumber(L, 1) * StackTraits<ObscuredVector3>.To(L, 2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ObscuredVector3, float>(L, 1))
            {
                ToLua.PushValue(L, StackTraits<ObscuredVector3>.To(L, 1) * (float)LuaDLL.lua_tonumber(L, 2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredVector3.op_Multiply");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210A8D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Division(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ToLua.PushValue(L, StackTraits<ObscuredVector3>.Check(L, 1) / (float)LuaDLL.luaL_checknumber(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210AB0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<ObscuredVector3, ObscuredVector3>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, StackTraits<ObscuredVector3>.To(L, 1) == StackTraits<ObscuredVector3>.To(L, 2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Vector3, ObscuredVector3>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, ToLua.ToVector3(L, 1) == StackTraits<ObscuredVector3>.To(L, 2));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ObscuredVector3, Vector3>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, StackTraits<ObscuredVector3>.To(L, 1) == ToLua.ToVector3(L, 2));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredVector3.op_Equality");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210B0C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            LuaDLL.lua_pushboolean(L, target.Equals(ToLua.ToVarObject(L, 2)));
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210B31C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
            LuaDLL.lua_pushinteger(L, target.GetHashCode());
            ToLua.SetBack(L, 1, target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210B560
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
                LuaDLL.lua_pushstring(L, target.ToString(ToLua.CheckString(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ObscuredVector3 target = (ObscuredVector3)ToLua.CheckObject(L, 1, typeof(ObscuredVector3));
                LuaDLL.lua_pushstring(L, target.ToString());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: CodeStage.AntiCheat.ObscuredTypes.ObscuredVector3.ToString");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x210B8F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_x(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ObscuredVector3 target = (ObscuredVector3)obj;
            LuaDLL.lua_pushnumber(L, target.x);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index x on a nil value"); }
    }

    // RVA: 0x210BAE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_y(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ObscuredVector3 target = (ObscuredVector3)obj;
            LuaDLL.lua_pushnumber(L, target.y);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index y on a nil value"); }
    }

    // RVA: 0x210BCD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_z(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ObscuredVector3 target = (ObscuredVector3)obj;
            LuaDLL.lua_pushnumber(L, target.z);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index z on a nil value"); }
    }

    // RVA: 0x210BEBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_x(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ObscuredVector3 target = (ObscuredVector3)obj;
            target.x = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index x on a nil value"); }
    }

    // RVA: 0x210C0D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_y(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ObscuredVector3 target = (ObscuredVector3)obj;
            target.y = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index y on a nil value"); }
    }

    // RVA: 0x210C2F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_z(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ObscuredVector3 target = (ObscuredVector3)obj;
            target.z = (float)LuaDLL.luaL_checknumber(L, 2);
            ToLua.SetBack(L, 1, target);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index z on a nil value"); }
    }

    // RVA: 0x210CCEC
    public CodeStage_AntiCheat_ObscuredTypes_ObscuredVector3Wrap() { }
}
