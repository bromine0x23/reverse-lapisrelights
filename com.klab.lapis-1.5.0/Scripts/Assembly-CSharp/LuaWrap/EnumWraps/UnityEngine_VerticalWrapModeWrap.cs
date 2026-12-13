// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.VerticalWrapMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_VerticalWrapModeWrap
{
    // RVA: 0x24CB03C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.VerticalWrapMode));
        L.RegVar("Truncate", get_Truncate, null);
        L.RegVar("Overflow", get_Overflow, null);
        L.EndEnum();
        TypeTraits<UnityEngine.VerticalWrapMode>.Check = CheckType;
        StackTraits<UnityEngine.VerticalWrapMode>.Push = Push;
    }

    // RVA: 0x24CB270
    private static void Push(IntPtr L, UnityEngine.VerticalWrapMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x24CB30C
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.VerticalWrapMode), L, pos);
    }

    // RVA: 0x24CAE30
    private static int get_Truncate(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.VerticalWrapMode.Truncate);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24CAECC
    private static int get_Overflow(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.VerticalWrapMode.Overflow);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24CAF6C
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.VerticalWrapMode e = (UnityEngine.VerticalWrapMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x24CB3C8
    public UnityEngine_VerticalWrapModeWrap() : base() { }
}
