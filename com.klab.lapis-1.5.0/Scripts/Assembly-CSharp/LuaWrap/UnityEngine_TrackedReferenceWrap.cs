// Assembly-CSharp 1.5.0 — IDA ARM64，无默认构造注册 RVA: 0x16EFFBC
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_TrackedReferenceWrap
{
    // RVA: 0x16EFDF0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(TrackedReference), typeof(object), null);
        L.RegFunction("Equals", Equals);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x16EF7D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TrackedReference arg0 = (TrackedReference)ToLua.ToObject(L, 1);
            TrackedReference arg1 = (TrackedReference)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16EF9E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            TrackedReference obj = (TrackedReference)ToLua.CheckObject<TrackedReference>(L, 1);
            object arg0 = ToLua.ToVarObject(L, 2);
            bool ret = obj != null ? obj.Equals(arg0) : arg0 == null;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16EFC00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            TrackedReference obj = (TrackedReference)ToLua.CheckObject<TrackedReference>(L, 1);
            int ret = obj.GetHashCode();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
