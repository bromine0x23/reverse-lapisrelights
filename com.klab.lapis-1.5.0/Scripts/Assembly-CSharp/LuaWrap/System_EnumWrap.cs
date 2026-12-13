// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_EnumWrap
//  来源：dump_model.json + IDA ARM64（0x1E7232C 等）
// =============================================================================

using System;
using LuaInterface;

public class System_EnumWrap
{
    // RVA: 0x1E7232C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Enum), null, null);
        L.RegFunction("GetTypeCode", GetTypeCode);
        L.RegFunction("GetValues", GetValues);
        L.RegFunction("GetNames", GetNames);
        L.RegFunction("GetName", GetName);
        L.RegFunction("IsDefined", IsDefined);
        L.RegFunction("GetUnderlyingType", GetUnderlyingType);
        L.RegFunction("CompareTo", CompareTo);
        L.RegFunction("ToString", ToString);
        L.RegFunction("Equals", Equals);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("Format", Format);
        L.RegFunction("Parse", Parse);
        L.RegFunction("ToObject", ToObject);
        L.RegFunction("ToInt", ToInt);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1E70418
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTypeCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, (int)Type.GetTypeCode(obj.GetType()));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E705CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetValues(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type t = (Type)ToLua.CheckObject(L, 1, typeof(Type));
            ToLua.Push(L, Enum.GetValues(t));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E7074C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNames(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type t = (Type)ToLua.CheckObject(L, 1, typeof(Type));
            ToLua.Push(L, Enum.GetNames(t));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E708CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type t = (Type)ToLua.CheckObject(L, 1, typeof(Type));
            object value = ToLua.ToObject(L, 2);
            ToLua.Push(L, Enum.GetName(t, value));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E70A90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsDefined(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Type t = (Type)ToLua.CheckObject(L, 1, typeof(Type));
            object value = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, Enum.IsDefined(t, value));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E70C54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetUnderlyingType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Type t = (Type)ToLua.CheckObject(L, 1, typeof(Type));
            ToLua.Push(L, Enum.GetUnderlyingType(t));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E70DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompareTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Enum obj = (Enum)ToLua.ToObject(L, 1);
            object target = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushinteger(L, obj.CompareTo(target));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E70FC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    ToLua.Push(L, ToLua.ToObject(L, 1).ToString());
                    return 1;
                case 2:
                    ToLua.Push(L, ((Enum)ToLua.ToObject(L, 1)).ToString(ToLua.CheckString(L, 2)));
                    return 1;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Enum.ToString");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E71308
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object a = ToLua.ToObject(L, 1);
            object b = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a != null && a.Equals(b));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E71500
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, obj.GetHashCode());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E716F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Format(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Type t = (Type)ToLua.CheckObject(L, 1, typeof(Type));
            object value = ToLua.ToObject(L, 2);
            string format = ToLua.CheckString(L, 3);
            ToLua.Push(L, Enum.Format(t, value, format));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E718D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Parse(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 2:
                    ToLua.Push(L, Enum.Parse((Type)ToLua.CheckObject(L, 1, typeof(Type)),
                        ToLua.CheckString(L, 2)));
                    return 1;
                case 3:
                    ToLua.Push(L, Enum.Parse((Type)ToLua.CheckObject(L, 1, typeof(Type)),
                        ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                    return 1;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Enum.Parse");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E71D40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToObject(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 2:
                    ToLua.Push(L, Enum.ToObject((Type)ToLua.CheckObject(L, 1, typeof(Type)),
                        ToLua.ToObject(L, 2)));
                    return 1;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Enum.ToObject");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E72190
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToInt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, Convert.ToInt32(obj));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E7279C
    public System_EnumWrap() { }
}
