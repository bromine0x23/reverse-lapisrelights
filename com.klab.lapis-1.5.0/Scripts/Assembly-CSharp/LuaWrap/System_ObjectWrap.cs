// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  System_ObjectWrap
//  来源：dump_model.json + IDA ARM64（0x1E75D00 等）
// =============================================================================

using System;
using LuaInterface;

public class System_ObjectWrap
{
    // RVA: 0x1E75D00
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(object), null, null);
        L.RegFunction("Equals", Equals);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("GetType", GetType);
        L.RegFunction("ToString", ToString);
        L.RegFunction("ReferenceEquals", ReferenceEquals);
        L.RegFunction("New", _CreateSystem_Object);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1E751A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSystem_Object(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: System.Object.New");
                return 0;
            }

            object obj = new object();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E75360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object arg0 = ToLua.ToObject(L, 1);
            object arg1 = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 != null && arg0.Equals(arg1));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E75510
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

    // RVA: 0x1E75698
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, obj.GetType());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E757F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            object obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, obj.ToString());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E75980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReferenceEquals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object arg0 = ToLua.ToObject(L, 1);
            object arg1 = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, object.ReferenceEquals(arg0, arg1));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E75B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object arg0 = ToLua.ToObject(L, 1);
            object arg1 = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E75C98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            return ToLua.Destroy(L);
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1E75FB0
    public System_ObjectWrap() { }
}
