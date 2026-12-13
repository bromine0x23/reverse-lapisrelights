// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.UI.GridLayoutGroup.Constraint
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_UI_GridLayoutGroup_ConstraintWrap
{
    // RVA: 0x1D08D9C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.UI.GridLayoutGroup.Constraint));
        L.RegVar("Flexible", get_Flexible, null);
        L.RegVar("FixedColumnCount", get_FixedColumnCount, null);
        L.RegVar("FixedRowCount", get_FixedRowCount, null);
        L.EndEnum();
        TypeTraits<UnityEngine.UI.GridLayoutGroup.Constraint>.Check = CheckType;
        StackTraits<UnityEngine.UI.GridLayoutGroup.Constraint>.Push = Push;
    }

    // RVA: 0x1D09014
    private static void Push(IntPtr L, UnityEngine.UI.GridLayoutGroup.Constraint arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x1D090B0
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.UI.GridLayoutGroup.Constraint), L, pos);
    }

    // RVA: 0x1D08AF0
    private static int get_Flexible(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.UI.GridLayoutGroup.Constraint.Flexible);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D08B8C
    private static int get_FixedColumnCount(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D08C2C
    private static int get_FixedRowCount(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.UI.GridLayoutGroup.Constraint.FixedRowCount);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D08CCC
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.UI.GridLayoutGroup.Constraint e = (UnityEngine.UI.GridLayoutGroup.Constraint)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D0916C
    public UnityEngine_UI_GridLayoutGroup_ConstraintWrap() : base() { }
}
