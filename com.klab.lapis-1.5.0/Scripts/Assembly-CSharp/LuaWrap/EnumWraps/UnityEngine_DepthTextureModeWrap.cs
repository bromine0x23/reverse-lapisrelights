// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.DepthTextureMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_DepthTextureModeWrap
{
    // RVA: 0x23DF774
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.DepthTextureMode));
        L.RegVar("None", get_None, null);
        L.RegVar("Depth", get_Depth, null);
        L.RegVar("DepthNormals", get_DepthNormals, null);
        L.RegVar("MotionVectors", get_MotionVectors, null);
        L.EndEnum();
        TypeTraits<UnityEngine.DepthTextureMode>.Check = CheckType;
        StackTraits<UnityEngine.DepthTextureMode>.Push = Push;
    }

    // RVA: 0x23DFA30
    private static void Push(IntPtr L, UnityEngine.DepthTextureMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x23DFACC
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.DepthTextureMode), L, pos);
    }

    // RVA: 0x23DF428
    private static int get_None(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.DepthTextureMode.None);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23DF4C4
    private static int get_Depth(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.DepthTextureMode.Depth);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23DF564
    private static int get_DepthNormals(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.DepthTextureMode.DepthNormals);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23DF604
    private static int get_MotionVectors(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.DepthTextureMode.MotionVectors);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23DF6A4
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.DepthTextureMode e = (UnityEngine.DepthTextureMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23DFB88
    public UnityEngine_DepthTextureModeWrap() : base() { }
}
