using System;
using System.Collections;
using LuaInterface;
using UnityEngine;

public class System_ArrayWrap
{
    // RVA: 0x1AD71E0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Array), typeof(object), null);
        L.RegFunction(".geti", get_Item);
        L.RegFunction(".seti", set_Item);
        L.RegFunction("ToTable", ToTable);
        L.RegFunction("GetLength", GetLength);
        L.RegFunction("GetLongLength", GetLongLength);
        L.RegFunction("GetLowerBound", GetLowerBound);
        L.RegFunction("GetValue", GetValue);
        L.RegFunction("SetValue", SetValue);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("GetUpperBound", GetUpperBound);
        L.RegFunction("CreateInstance", CreateInstance);
        L.RegFunction("BinarySearch", BinarySearch);
        L.RegFunction("Clear", Clear);
        L.RegFunction("Clone", Clone);
        L.RegFunction("Copy", Copy);
        L.RegFunction("IndexOf", IndexOf);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("LastIndexOf", LastIndexOf);
        L.RegFunction("Reverse", Reverse);
        L.RegFunction("Sort", Sort);
        L.RegFunction("CopyTo", CopyTo);
        L.RegFunction("ConstrainedCopy", ConstrainedCopy);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Length", get_Length, null);
        L.RegVar("LongLength", get_LongLength, null);
        L.RegVar("Rank", get_Rank, null);
        L.RegVar("IsSynchronized", get_IsSynchronized, null);
        L.RegVar("SyncRoot", get_SyncRoot, null);
        L.RegVar("IsFixedSize", get_IsFixedSize, null);
        L.RegVar("IsReadOnly", get_IsReadOnly, null);
        L.EndClass();
    }

    // RVA: 0x1AD7A48
    private static bool GetPrimitiveValue(IntPtr L, object obj, Type t, int index)
    {
        if (t == typeof(float))
        {
            LuaDLL.lua_pushnumber(L, ((float[])obj)[index]);
            return true;
        }
        if (t == typeof(int))
        {
            LuaDLL.lua_pushinteger(L, ((int[])obj)[index]);
            return true;
        }
        if (t == typeof(double))
        {
            LuaDLL.lua_pushnumber(L, ((double[])obj)[index]);
            return true;
        }
        if (t == typeof(bool))
        {
            LuaDLL.lua_pushboolean(L, ((bool[])obj)[index]);
            return true;
        }
        if (t == typeof(long))
        {
            LuaDLL.tolua_pushint64(L, ((long[])obj)[index]);
            return true;
        }
        if (t == typeof(ulong))
        {
            LuaDLL.tolua_pushuint64(L, ((ulong[])obj)[index]);
            return true;
        }
        if (t == typeof(sbyte))
        {
            LuaDLL.lua_pushnumber(L, ((sbyte[])obj)[index]);
            return true;
        }
        if (t == typeof(byte))
        {
            LuaDLL.lua_pushnumber(L, ((byte[])obj)[index]);
            return true;
        }
        if (t == typeof(short))
        {
            LuaDLL.lua_pushnumber(L, ((short[])obj)[index]);
            return true;
        }
        if (t == typeof(ushort))
        {
            LuaDLL.lua_pushnumber(L, ((ushort[])obj)[index]);
            return true;
        }
        if (t == typeof(char))
        {
            LuaDLL.lua_pushnumber(L, ((char[])obj)[index]);
            return true;
        }
        if (t == typeof(uint))
        {
            LuaDLL.lua_pushnumber(L, ((uint[])obj)[index]);
            return true;
        }
        return false;
    }

    // RVA: 0x1ACE750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            Array array = ToLua.ToObject(L, 1) as Array;
            if (array == null) throw new LuaException("trying to index an invalid object reference");
            int index = LuaDLL.lua_tointeger(L, 2);
            if (index >= array.Length)
                throw new LuaException("array index out of bounds: " + index + " " + array.Length);
            Type t = array.GetType().GetElementType();
            if (t.IsValueType)
            {
                if (t.IsPrimitive)
                {
                    if (GetPrimitiveValue(L, array, t, index)) return 1;
                }
                else if (t == typeof(Vector3))
                {
                    ToLua.Push(L, ((Vector3[])array)[index]);
                    return 1;
                }
                else if (t == typeof(Quaternion))
                {
                    ToLua.Push(L, ((Quaternion[])array)[index]);
                    return 1;
                }
                else if (t == typeof(Vector2))
                {
                    ToLua.Push(L, ((Vector2[])array)[index]);
                    return 1;
                }
                else if (t == typeof(Vector4))
                {
                    ToLua.Push(L, ((Vector4[])array)[index]);
                    return 1;
                }
                else if (t == typeof(Color))
                {
                    ToLua.Push(L, ((Color[])array)[index]);
                    return 1;
                }
            }
            ToLua.Push(L, array.GetValue(index));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD8264
    private static bool SetPrimitiveValue(IntPtr L, object obj, Type t, int index)
    {
        if (t == typeof(float))
        {
            ((float[])obj)[index] = (float)LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        if (t == typeof(int))
        {
            ((int[])obj)[index] = LuaDLL.luaL_checkinteger(L, 3);
            return true;
        }
        if (t == typeof(double))
        {
            ((double[])obj)[index] = LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        if (t == typeof(bool))
        {
            ((bool[])obj)[index] = LuaDLL.luaL_checkboolean(L, 3);
            return true;
        }
        if (t == typeof(long))
        {
            ((long[])obj)[index] = LuaDLL.tolua_toint64(L, 3);
            return true;
        }
        if (t == typeof(ulong))
        {
            ((ulong[])obj)[index] = LuaDLL.tolua_touint64(L, 3);
            return true;
        }
        if (t == typeof(sbyte))
        {
            ((sbyte[])obj)[index] = (sbyte)LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        if (t == typeof(byte))
        {
            ((byte[])obj)[index] = (byte)LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        if (t == typeof(short))
        {
            ((short[])obj)[index] = (short)LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        if (t == typeof(ushort))
        {
            ((ushort[])obj)[index] = (ushort)LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        if (t == typeof(char))
        {
            ((char[])obj)[index] = (char)LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        if (t == typeof(uint))
        {
            ((uint[])obj)[index] = (uint)LuaDLL.luaL_checknumber(L, 3);
            return true;
        }
        return false;
    }

    // RVA: 0x1ACF090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Item(IntPtr L)
    {
        try
        {
            Array array = ToLua.ToObject(L, 1) as Array;
            if (array == null) throw new LuaException("trying to index an invalid object reference");
            int index = LuaDLL.lua_tointeger(L, 2);
            Type t = array.GetType().GetElementType();
            if (t.IsValueType)
            {
                if (t.IsPrimitive)
                {
                    if (SetPrimitiveValue(L, array, t, index)) return 0;
                }
                else if (t == typeof(Vector3))
                {
                    ((Vector3[])array)[index] = ToLua.ToVector3(L, 3);
                    return 0;
                }
                else if (t == typeof(Quaternion))
                {
                    ((Quaternion[])array)[index] = ToLua.ToQuaternion(L, 3);
                    return 0;
                }
                else if (t == typeof(Vector2))
                {
                    ((Vector2[])array)[index] = ToLua.ToVector2(L, 3);
                    return 0;
                }
                else if (t == typeof(Vector4))
                {
                    ((Vector4[])array)[index] = ToLua.ToVector4(L, 3);
                    return 0;
                }
                else if (t == typeof(Color))
                {
                    ((Color[])array)[index] = ToLua.ToColor(L, 3);
                    return 0;
                }
            }
            if (!TypeChecker.CheckType(L, t, 3))
                return LuaDLL.luaL_typerror(L, 3, LuaMisc.GetTypeName(t));
            object value = ToLua.CheckVarObject(L, 3, t);
            array.SetValue(TypeChecker.ChangeType(value, t), index);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ACF8B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Length(IntPtr L)
    {
        try
        {
            Array array = ToLua.ToObject(L, 1) as Array;
            if (array == null) throw new LuaException("trying to index an invalid object reference");
            LuaDLL.lua_pushinteger(L, array.Length);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1ACFA98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToTable(IntPtr L)
    {
        try
        {
            Array array = ToLua.ToObject(L, 1) as Array;
            if (array == null) throw new LuaException("trying to index an invalid object reference");
            int length = array.Length;
            LuaDLL.lua_createtable(L, length, 0);
            Type t = array.GetType().GetElementType();
            if (t == typeof(float))
            {
                var values = (float[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(Vector3))
            {
                var values = (Vector3[])array;
                for (int i = 0; i < length; i++)
                {
                    ToLua.Push(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(int))
            {
                var values = (int[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushinteger(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(Quaternion))
            {
                var values = (Quaternion[])array;
                for (int i = 0; i < length; i++)
                {
                    ToLua.Push(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(double))
            {
                var values = (double[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(Vector2))
            {
                var values = (Vector2[])array;
                for (int i = 0; i < length; i++)
                {
                    ToLua.Push(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(bool))
            {
                var values = (bool[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushboolean(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(Vector4))
            {
                var values = (Vector4[])array;
                for (int i = 0; i < length; i++)
                {
                    ToLua.Push(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(long))
            {
                var values = (long[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.tolua_pushint64(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(Color))
            {
                var values = (Color[])array;
                for (int i = 0; i < length; i++)
                {
                    ToLua.Push(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(ulong))
            {
                var values = (ulong[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.tolua_pushuint64(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(byte))
            {
                var values = (byte[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(sbyte))
            {
                var values = (sbyte[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(char))
            {
                var values = (char[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(uint))
            {
                var values = (uint[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(short))
            {
                var values = (short[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            if (t == typeof(ushort))
            {
                var values = (ushort[])array;
                for (int i = 0; i < length; i++)
                {
                    LuaDLL.lua_pushnumber(L, values[i]);
                    LuaDLL.lua_rawseti(L, -2, i + 1);
                }
                return 1;
            }
            for (int i = 0; i < array.Length; i++)
            {
                ToLua.Push(L, array.GetValue(i));
                LuaDLL.lua_rawseti(L, -2, i + 1);
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD0ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            LuaDLL.lua_pushinteger(L, array.GetLength((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD10BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLongLength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            LuaDLL.lua_pushnumber(L, array.GetLongLength((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD12A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLowerBound(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            LuaDLL.lua_pushinteger(L, array.GetLowerBound((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD1494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<long, long, long>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                ToLua.Push(L, array.GetValue((long)LuaDLL.lua_tonumber(L, 2), (long)LuaDLL.lua_tonumber(L, 3), (long)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<long, long>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                ToLua.Push(L, array.GetValue((long)LuaDLL.lua_tonumber(L, 2), (long)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<long>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                ToLua.Push(L, array.GetValue((long)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, int>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                ToLua.Push(L, array.GetValue((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<int, int, int>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                ToLua.Push(L, array.GetValue((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (TypeChecker.CheckParamsType<long>(L, 2, count - 1))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                ToLua.Push(L, array.GetValue(ToLua.ToParamsNumber<long>(L, 2, count - 1)));
                return 1;
            }
            if (TypeChecker.CheckParamsType<int>(L, 2, count - 1))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                ToLua.Push(L, array.GetValue(ToLua.ToParamsNumber<int>(L, 2, count - 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.GetValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD1EC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5 && TypeChecker.CheckTypes<object, int, int, int>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                array.SetValue(ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<object, int, int>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                array.SetValue(ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<object, long>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                array.SetValue(ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (long)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<object, long, long>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                array.SetValue(ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (long)LuaDLL.lua_tonumber(L, 3), (long)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<object, long, long, long>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                array.SetValue(ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (long)LuaDLL.lua_tonumber(L, 3), (long)LuaDLL.lua_tonumber(L, 4), (long)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (TypeChecker.CheckTypes<object>(L, 2) && TypeChecker.CheckParamsType<long>(L, 3, count - 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                array.SetValue(ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), ToLua.ToParamsNumber<long>(L, 3, count - 2));
                return 0;
            }
            if (TypeChecker.CheckTypes<object>(L, 2) && TypeChecker.CheckParamsType<int>(L, 3, count - 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                array.SetValue(ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), ToLua.ToParamsNumber<int>(L, 3, count - 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.SetValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD2AFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            ToLua.Push(L, array.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD2C9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetUpperBound(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            LuaDLL.lua_pushinteger(L, array.GetUpperBound((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD2E88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateInstance(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<Type, int, int, int>(L, 1))
            {
                ToLua.Push(L, Array.CreateInstance((Type)ToLua.ToObject(L, 1), (int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Type, int[], int[]>(L, 1))
            {
                ToLua.Push(L, Array.CreateInstance((Type)ToLua.ToObject(L, 1), ToLua.CheckNumberArray<int>(L, 2), ToLua.CheckNumberArray<int>(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Type, int>(L, 1))
            {
                ToLua.Push(L, Array.CreateInstance((Type)ToLua.ToObject(L, 1), (int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Type, int, int>(L, 1))
            {
                ToLua.Push(L, Array.CreateInstance((Type)ToLua.ToObject(L, 1), (int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (TypeChecker.CheckTypes<Type>(L, 1) && TypeChecker.CheckParamsType<long>(L, 2, count - 1))
            {
                ToLua.Push(L, Array.CreateInstance((Type)ToLua.ToObject(L, 1), ToLua.ToParamsNumber<long>(L, 2, count - 1)));
                return 1;
            }
            if (TypeChecker.CheckTypes<Type>(L, 1) && TypeChecker.CheckParamsType<int>(L, 2, count - 1))
            {
                ToLua.Push(L, Array.CreateInstance((Type)ToLua.ToObject(L, 1), ToLua.ToParamsNumber<int>(L, 2, count - 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.CreateInstance");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD376C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BinarySearch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.BinarySearch(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType())));
                return 1;
            }
            if (count == 4)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.BinarySearch(array, (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVarObject(L, 4, array.GetType().GetElementType())));
                return 1;
            }
            if (count == 5)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.BinarySearch(array, (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVarObject(L, 4, array.GetType().GetElementType()), (IComparer)ToLua.CheckObject<IComparer>(L, 5)));
                return 1;
            }
            if (count == 3)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.BinarySearch(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (IComparer)ToLua.CheckObject<IComparer>(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.BinarySearch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD3E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            Array.Clear(array, (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD40B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clone(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            ToLua.Push(L, array.Clone());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD4254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Copy(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5 && TypeChecker.CheckTypes<long, Array, long, long>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Copy(array, LuaDLL.tolua_toint64(L, 2), (Array)ToLua.ToObject(L, 3), LuaDLL.tolua_toint64(L, 4), LuaDLL.tolua_toint64(L, 5));
                return 0;
            }
            if (count == 3)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Copy(array, (Array)ToLua.CheckObject<Array>(L, 2), LuaDLL.tolua_checkint64(L, 3));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<int, Array, int, int>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Copy(array, (int)LuaDLL.lua_tonumber(L, 2), (Array)ToLua.ToObject(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.Copy");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD482C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.IndexOf(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.IndexOf(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.IndexOf(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType())));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.IndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD4D40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            array.Initialize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD4EC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LastIndexOf(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.LastIndexOf(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.LastIndexOf(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType()), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                LuaDLL.lua_pushinteger(L, Array.LastIndexOf(array, ToLua.ToVarObject(L, 2, array.GetType().GetElementType())));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.LastIndexOf");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD53DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reverse(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Reverse(array, (int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 1)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Reverse(array);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.Reverse");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD56C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sort(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array);
                return 0;
            }
            if (count == 5)
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array, (Array)ToLua.CheckObject<Array>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (IComparer)ToLua.CheckObject<IComparer>(L, 5));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<Array, IComparer>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array, (Array)ToLua.ToObject(L, 2), (IComparer)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<int, int, IComparer>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array, (int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (IComparer)ToLua.ToObject(L, 4));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<IComparer>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array, (IComparer)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, int>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array, (int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<Array, int, int>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array, (Array)ToLua.ToObject(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Array>(L, 2))
            {
                var array = (Array)ToLua.CheckObject<Array>(L, 1);
                Array.Sort(array, (Array)ToLua.ToObject(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: System.Array.Sort");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD627C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            array.CopyTo((Array)ToLua.CheckObject<Array>(L, 2), (long)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD64A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ConstrainedCopy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            var array = (Array)ToLua.CheckObject<Array>(L, 1);
            Array.ConstrainedCopy(array, (int)LuaDLL.luaL_checknumber(L, 2), (Array)ToLua.CheckObject<Array>(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1AD670C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LongLength(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Array)obj).LongLength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index LongLength on a nil value"); }
    }

    // RVA: 0x1AD68E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Rank(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Array)obj).Rank);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index Rank on a nil value"); }
    }

    // RVA: 0x1AD6AB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsSynchronized(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Array)obj).IsSynchronized);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsSynchronized on a nil value"); }
    }

    // RVA: 0x1AD6C88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SyncRoot(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Array)obj).SyncRoot);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index SyncRoot on a nil value"); }
    }

    // RVA: 0x1AD6E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFixedSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Array)obj).IsFixedSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsFixedSize on a nil value"); }
    }

    // RVA: 0x1AD700C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsReadOnly(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Array)obj).IsReadOnly);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsReadOnly on a nil value"); }
    }

    // RVA: 0x1AD8AE8
    public System_ArrayWrap() { }
}
