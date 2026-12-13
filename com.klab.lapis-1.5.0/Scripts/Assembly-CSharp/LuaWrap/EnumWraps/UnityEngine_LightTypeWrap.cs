// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.LightType
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_LightTypeWrap
{
    // RVA: 0x26F723C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.LightType));
        L.RegVar("Spot", get_Spot, null);
        L.RegVar("Directional", get_Directional, null);
        L.RegVar("Point", get_Point, null);
        L.RegVar("Area", get_Area, null);
        L.RegVar("Rectangle", get_Rectangle, null);
        L.RegVar("Disc", get_Disc, null);
        L.EndEnum();
        TypeTraits<UnityEngine.LightType>.Check = CheckType;
        StackTraits<UnityEngine.LightType>.Push = Push;
    }

    // RVA: 0x26F7580
    private static void Push(IntPtr L, UnityEngine.LightType arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x26F761C
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.LightType), L, pos);
    }

    // RVA: 0x26F6DB0
    private static int get_Spot(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.LightType.Spot);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F6E4C
    private static int get_Directional(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.LightType.Directional);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F6EEC
    private static int get_Point(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.LightType.Point);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F6F8C
    private static int get_Area(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.LightType.Area);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F702C
    private static int get_Rectangle(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.LightType.Rectangle);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F70CC
    private static int get_Disc(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.LightType.Disc);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F716C
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.LightType e = (UnityEngine.LightType)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x26F76D8
    public UnityEngine_LightTypeWrap() : base() { }
}
