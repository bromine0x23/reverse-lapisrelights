// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.SkinWeights
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_SkinWeightsWrap
{
    // RVA: 0x16D59A4
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.SkinWeights));
        L.RegVar("OneBone", get_OneBone, null);
        L.RegVar("TwoBones", get_TwoBones, null);
        L.RegVar("FourBones", get_FourBones, null);
        L.RegVar("Unlimited", get_Unlimited, null);
        L.EndEnum();
        TypeTraits<UnityEngine.SkinWeights>.Check = CheckType;
        StackTraits<UnityEngine.SkinWeights>.Push = Push;
    }

    // RVA: 0x16D5C60
    private static void Push(IntPtr L, UnityEngine.SkinWeights arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x16D5CFC
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.SkinWeights), L, pos);
    }

    // RVA: 0x16D5654
    private static int get_OneBone(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.SkinWeights.OneBone);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16D56F4
    private static int get_TwoBones(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.SkinWeights.TwoBones);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16D5794
    private static int get_FourBones(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.SkinWeights.FourBones);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16D5834
    private static int get_Unlimited(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.SkinWeights.Unlimited);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16D58D4
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.SkinWeights e = (UnityEngine.SkinWeights)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16D5DB8
    public UnityEngine_SkinWeightsWrap() : base() { }
}
