// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.WrapMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_WrapModeWrap
{
    // RVA: 0x24DEBCC
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.WrapMode));
        L.RegVar("Once", get_Once, null);
        L.RegVar("Loop", get_Loop, null);
        L.RegVar("PingPong", get_PingPong, null);
        L.RegVar("Default", get_Default, null);
        L.RegVar("ClampForever", get_ClampForever, null);
        L.RegVar("Clamp", get_Clamp, null);
        L.EndEnum();
        TypeTraits<UnityEngine.WrapMode>.Check = CheckType;
        StackTraits<UnityEngine.WrapMode>.Push = Push;
    }

    // RVA: 0x24DEF10
    private static void Push(IntPtr L, UnityEngine.WrapMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x24DEFAC
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.WrapMode), L, pos);
    }

    // RVA: 0x24DE740
    private static int get_Once(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.WrapMode.Once);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24DE7E0
    private static int get_Loop(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.WrapMode.Loop);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24DE880
    private static int get_PingPong(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.WrapMode.PingPong);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24DE920
    private static int get_Default(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.WrapMode.Default);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24DE9BC
    private static int get_ClampForever(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.WrapMode.ClampForever);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24DEA5C
    private static int get_Clamp(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.WrapMode.Clamp);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24DEAFC
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.WrapMode e = (UnityEngine.WrapMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24DF068
    public UnityEngine_WrapModeWrap() : base() { }
}
