// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.ScreenOrientation
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_ScreenOrientationWrap
{
    // RVA: 0x2412934
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.ScreenOrientation));
        L.RegVar("Unknown", get_Unknown, null);
        L.RegVar("Portrait", get_Portrait, null);
        L.RegVar("PortraitUpsideDown", get_PortraitUpsideDown, null);
        L.RegVar("LandscapeLeft", get_LandscapeLeft, null);
        L.RegVar("LandscapeRight", get_LandscapeRight, null);
        L.RegVar("AutoRotation", get_AutoRotation, null);
        L.RegVar("Landscape", get_Landscape, null);
        L.EndEnum();
        TypeTraits<UnityEngine.ScreenOrientation>.Check = CheckType;
        StackTraits<UnityEngine.ScreenOrientation>.Push = Push;
    }

    // RVA: 0x2412CBC
    private static void Push(IntPtr L, UnityEngine.ScreenOrientation arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x2412D58
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.ScreenOrientation), L, pos);
    }

    // RVA: 0x2412408
    private static int get_Unknown(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.ScreenOrientation.Unknown);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24124A4
    private static int get_Portrait(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.ScreenOrientation.Portrait);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2412544
    private static int get_PortraitUpsideDown(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.ScreenOrientation.PortraitUpsideDown);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24125E4
    private static int get_LandscapeLeft(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.ScreenOrientation.LandscapeLeft);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2412684
    private static int get_LandscapeRight(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.ScreenOrientation.LandscapeRight);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2412724
    private static int get_AutoRotation(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.ScreenOrientation.AutoRotation);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24127C4
    private static int get_Landscape(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.ScreenOrientation.Landscape);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2412864
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.ScreenOrientation e = (UnityEngine.ScreenOrientation)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2412E14
    public UnityEngine_ScreenOrientationWrap() : base() { }
}
