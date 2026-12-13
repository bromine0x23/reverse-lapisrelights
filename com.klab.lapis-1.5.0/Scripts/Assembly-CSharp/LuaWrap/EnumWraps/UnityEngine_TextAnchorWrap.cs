// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.TextAnchor
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_TextAnchorWrap
{
    // RVA: 0x16DE0F8
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.TextAnchor));
        L.RegVar("UpperLeft", get_UpperLeft, null);
        L.RegVar("UpperCenter", get_UpperCenter, null);
        L.RegVar("UpperRight", get_UpperRight, null);
        L.RegVar("MiddleLeft", get_MiddleLeft, null);
        L.RegVar("MiddleCenter", get_MiddleCenter, null);
        L.RegVar("MiddleRight", get_MiddleRight, null);
        L.RegVar("LowerLeft", get_LowerLeft, null);
        L.RegVar("LowerCenter", get_LowerCenter, null);
        L.RegVar("LowerRight", get_LowerRight, null);
        L.EndEnum();
        TypeTraits<UnityEngine.TextAnchor>.Check = CheckType;
        StackTraits<UnityEngine.TextAnchor>.Push = Push;
    }

    // RVA: 0x16DE508
    private static void Push(IntPtr L, UnityEngine.TextAnchor arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x16DE5A4
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.TextAnchor), L, pos);
    }

    // RVA: 0x16DDA8C
    private static int get_UpperLeft(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.UpperLeft);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDB28
    private static int get_UpperCenter(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.UpperCenter);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDBC8
    private static int get_UpperRight(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.UpperRight);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDC68
    private static int get_MiddleLeft(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.MiddleLeft);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDD08
    private static int get_MiddleCenter(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.MiddleCenter);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDDA8
    private static int get_MiddleRight(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.MiddleRight);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDE48
    private static int get_LowerLeft(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.LowerLeft);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDEE8
    private static int get_LowerCenter(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.LowerCenter);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDF88
    private static int get_LowerRight(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.TextAnchor.LowerRight);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DE028
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.TextAnchor e = (UnityEngine.TextAnchor)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DE660
    public UnityEngine_TextAnchorWrap() : base() { }
}
