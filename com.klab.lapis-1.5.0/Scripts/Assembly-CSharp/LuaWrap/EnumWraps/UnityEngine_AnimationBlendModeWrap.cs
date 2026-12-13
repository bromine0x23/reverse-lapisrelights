// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.AnimationBlendMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_AnimationBlendModeWrap
{
    // RVA: 0x1EE68D8
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.AnimationBlendMode));
        L.RegVar("Blend", get_Blend, null);
        L.RegVar("Additive", get_Additive, null);
        L.EndEnum();
        TypeTraits<UnityEngine.AnimationBlendMode>.Check = CheckType;
        StackTraits<UnityEngine.AnimationBlendMode>.Push = Push;
    }

    // RVA: 0x1EE6B0C
    private static void Push(IntPtr L, UnityEngine.AnimationBlendMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x1EE6BA8
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.AnimationBlendMode), L, pos);
    }

    // RVA: 0x1EE66CC
    private static int get_Blend(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.AnimationBlendMode.Blend);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1EE6768
    private static int get_Additive(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.AnimationBlendMode.Additive);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1EE6808
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.AnimationBlendMode e = (UnityEngine.AnimationBlendMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1EE6C64
    public UnityEngine_AnimationBlendModeWrap() : base() { }
}
