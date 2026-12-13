// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.CameraClearFlags
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_CameraClearFlagsWrap
{
    // RVA: 0x1423B30
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.CameraClearFlags));
        L.RegVar("Skybox", get_Skybox, null);
        L.RegVar("Color", get_Color, null);
        L.RegVar("SolidColor", get_SolidColor, null);
        L.RegVar("Depth", get_Depth, null);
        L.RegVar("Nothing", get_Nothing, null);
        L.EndEnum();
        TypeTraits<UnityEngine.CameraClearFlags>.Check = CheckType;
        StackTraits<UnityEngine.CameraClearFlags>.Push = Push;
    }

    // RVA: 0x1423E30
    private static void Push(IntPtr L, UnityEngine.CameraClearFlags arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x1423ECC
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.CameraClearFlags), L, pos);
    }

    // RVA: 0x1423740
    private static int get_Skybox(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.CameraClearFlags.Skybox);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x14237E0
    private static int get_Color(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.CameraClearFlags.Color);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1423880
    private static int get_SolidColor(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.CameraClearFlags.SolidColor);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1423920
    private static int get_Depth(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.CameraClearFlags.Depth);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x14239C0
    private static int get_Nothing(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.CameraClearFlags.Nothing);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1423A60
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.CameraClearFlags e = (UnityEngine.CameraClearFlags)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1423F88
    public UnityEngine_CameraClearFlagsWrap() : base() { }
}
