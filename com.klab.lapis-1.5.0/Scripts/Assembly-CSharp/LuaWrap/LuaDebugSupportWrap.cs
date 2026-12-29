// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaDebugSupportWrap
//  来源：dump_model.json + IDA ARM64
//        Register 0x2288038 / GetInstance 0x22879E0 / StartDebug 0x2287B3C
//        op_Equality 0x2287CBC / get_EnabledLuaDebug 0x2287EF8
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class LuaDebugSupportWrap
{
    // RVA: 0x2288038
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LuaDebugSupport), typeof(MonoBehaviour), null);
        L.RegFunction("GetInstance", GetInstance);
        L.RegFunction("StartDebug", StartDebug);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("EnabledLuaDebug", get_EnabledLuaDebug, null);
        L.EndClass();
    }

    // RVA: 0x22879E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInstance(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDebugSupport obj = LuaDebugSupport.GetInstance();
            ToLua.Push(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2287B3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartDebug(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDebugSupport obj = (LuaDebugSupport)ToLua.CheckObject(L, 1, typeof(LuaDebugSupport));
            obj.StartDebug();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2287CBC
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2287EF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EnabledLuaDebug(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, LuaDebugSupport.EnabledLuaDebug);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x22882A4
    public LuaDebugSupportWrap() { }
}
