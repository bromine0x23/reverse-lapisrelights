// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface_InjectTypeWrap
//  来源：dump_model.json + IDA ARM64（0x1F807E4 / 0x1F80718 等）
// =============================================================================

using System;
using LuaInterface;

public class LuaInterface_InjectTypeWrap
{
    // RVA: 0x1F807E4
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(InjectType));
        L.RegVar("None", get_None, null);
        L.RegVar("After", get_After, null);
        L.RegVar("Before", get_Before, null);
        L.RegVar("Replace", get_Replace, null);
        L.RegVar("ReplaceWithPreInvokeBase", get_ReplaceWithPreInvokeBase, null);
        L.RegVar("ReplaceWithPostInvokeBase", get_ReplaceWithPostInvokeBase, null);
        L.RegFunction("IntToEnum", IntToEnum);
        L.EndEnum();
    }

    // RVA: 0x1F80B28
    private static void Push(IntPtr L, InjectType arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x1F80BC0
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(InjectType), L, pos);
    }

    // RVA: 0x1F80374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_None(IntPtr L)
    {
        ToLua.Push(L, InjectType.None);
        return 1;
    }

    // RVA: 0x1F8040C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_After(IntPtr L)
    {
        ToLua.Push(L, InjectType.After);
        return 1;
    }

    // RVA: 0x1F804A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Before(IntPtr L)
    {
        ToLua.Push(L, InjectType.Before);
        return 1;
    }

    // RVA: 0x1F80544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Replace(IntPtr L)
    {
        ToLua.Push(L, InjectType.Replace);
        return 1;
    }

    // RVA: 0x1F805E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ReplaceWithPreInvokeBase(IntPtr L)
    {
        ToLua.Push(L, InjectType.ReplaceWithPreInvokeBase);
        return 1;
    }

    // RVA: 0x1F8067C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ReplaceWithPostInvokeBase(IntPtr L)
    {
        ToLua.Push(L, InjectType.ReplaceWithPostInvokeBase);
        return 1;
    }

    // RVA: 0x1F80718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IntToEnum(IntPtr L)
    {
        InjectType e = (InjectType)(int)LuaDLL.lua_tonumber(L, 1);
        ToLua.Push(L, e);
        return 1;
    }

    // RVA: 0x1F80C78
    public LuaInterface_InjectTypeWrap() { }
}
