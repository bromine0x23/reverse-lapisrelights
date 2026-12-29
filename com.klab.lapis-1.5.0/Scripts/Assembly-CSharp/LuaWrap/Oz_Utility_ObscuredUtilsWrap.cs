// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19A9F44
using System;
using CodeStage.AntiCheat.ObscuredTypes;
using LuaInterface;
using Oz.Utility;
using UnityEngine;

public class Oz_Utility_ObscuredUtilsWrap
{
    // RVA: 0x19A9D14
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ObscuredUtils), null, null);
        L.RegFunction("GetObscuredInt", GetObscuredInt);
        L.RegFunction("GetObscuredDouble", GetObscuredDouble);
        L.RegFunction("GetObscuredString", GetObscuredString);
        L.RegFunction("GetObscuredVec", GetObscuredVec);
        L.RegFunction("New", _CreateOz_Utility_ObscuredUtils);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x19A9550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Utility_ObscuredUtils(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Utility.ObscuredUtils.New");
            ToLua.PushObject(L, new ObscuredUtils());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A9708
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObscuredInt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
            ObscuredInt arg1 = ObscuredUtils.GetObscuredInt(arg0);
            ToLua.PushValue(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A98A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObscuredDouble(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            double arg0 = LuaDLL.luaL_checknumber(L, 1);
            ObscuredDouble arg1 = ObscuredUtils.GetObscuredDouble(arg0);
            ToLua.PushValue(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A9A3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObscuredString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            ObscuredString arg1 = ObscuredUtils.GetObscuredString(arg0);
            ToLua.PushSealed(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x19A9B9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetObscuredVec(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 1);
            ObscuredVector3 arg1 = ObscuredUtils.GetObscuredVec(arg0);
            ToLua.PushValue(L, arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
