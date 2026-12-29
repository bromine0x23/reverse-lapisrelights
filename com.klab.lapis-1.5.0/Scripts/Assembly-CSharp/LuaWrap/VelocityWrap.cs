// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2C70CCC
using System;
using LuaInterface;
using UnityEngine;

public class VelocityWrap
{
    // RVA: 0x2C70AB0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Velocity), typeof(MonoBehaviour), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("velocity", get_velocity, set_velocity);
        L.RegVar("power", get_power, set_power);
        L.EndClass();
    }

    // RVA: 0x2C70184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C703C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((Velocity)o).velocity;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x2C7056C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_power(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Velocity)o).power;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index power on a nil value"); }
    }

    // RVA: 0x2C7073C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_velocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Velocity)o).velocity = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x2C708E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_power(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Velocity)o).power = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index power on a nil value"); }
    }
}
