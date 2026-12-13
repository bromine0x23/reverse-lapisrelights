// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SupportMailWrap / Oz_Framework_Utility_TypeUtilWrap
//  来源：dump_model.json + IDA ARM64（0x1ACC328 / 0x209D964）
// =============================================================================

using System;
using LuaInterface;

public class SupportMailWrap
{
    // RVA: 0x1ACC328
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("SupportMail");
        L.RegFunction("RunMail", RunMail);
        L.RegVar("StrStorage", get_StrStorage, null);
        L.EndStaticLibs();
    }

    // RVA: 0x1ACC080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RunMail(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            string arg2 = ToLua.CheckString(L, 3);
            SupportMail.RunMail(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1ACC1FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_StrStorage(IntPtr L)
    {
        try
        {
            ToLua.Push(L, SupportMail.StrStorage);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1ACC424
    public SupportMailWrap() { }
}

public class Oz_Framework_Utility_TypeUtilWrap
{
    // RVA: 0x209D964
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("TypeUtil");
        L.RegFunction("IsTypeOf", IsTypeOf);
        L.RegFunction("GetType", GetType);
        L.EndStaticLibs();
    }

    // RVA: 0x209D670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsTypeOf(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object arg0 = ToLua.ToObject(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            LuaDLL.lua_pushboolean(L, Oz.Framework.Utility.TypeUtil.IsTypeOf(arg0, arg1));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209D80C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            ToLua.Push(L, Oz.Framework.Utility.TypeUtil.GetType(arg0));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209DA5C
    public Oz_Framework_Utility_TypeUtilWrap() { }
}
