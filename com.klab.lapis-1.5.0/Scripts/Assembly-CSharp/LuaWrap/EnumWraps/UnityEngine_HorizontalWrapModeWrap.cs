// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.HorizontalWrapMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_HorizontalWrapModeWrap
{
    // RVA: 0x24C01B4
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.HorizontalWrapMode));
        L.RegVar("Wrap", get_Wrap, null);
        L.RegVar("Overflow", get_Overflow, null);
        L.EndEnum();
        TypeTraits<UnityEngine.HorizontalWrapMode>.Check = CheckType;
        StackTraits<UnityEngine.HorizontalWrapMode>.Push = Push;
    }

    // RVA: 0x24C03E8
    private static void Push(IntPtr L, UnityEngine.HorizontalWrapMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x24C0484
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.HorizontalWrapMode), L, pos);
    }

    // RVA: 0x24BFFA8
    private static int get_Wrap(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.HorizontalWrapMode.Wrap);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24C0044
    private static int get_Overflow(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.HorizontalWrapMode.Overflow);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24C00E4
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.HorizontalWrapMode e = (UnityEngine.HorizontalWrapMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24C0540
    public UnityEngine_HorizontalWrapModeWrap() : base() { }
}
