// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：DG.Tweening.RotateMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class DG_Tweening_RotateModeWrap
{
    // RVA: 0x206CB78
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(DG.Tweening.RotateMode));
        L.RegVar("Fast", get_Fast, null);
        L.RegVar("FastBeyond360", get_FastBeyond360, null);
        L.RegVar("WorldAxisAdd", get_WorldAxisAdd, null);
        L.RegVar("LocalAxisAdd", get_LocalAxisAdd, null);
        L.EndEnum();
        TypeTraits<DG.Tweening.RotateMode>.Check = CheckType;
        StackTraits<DG.Tweening.RotateMode>.Push = Push;
    }

    // RVA: 0x206CE34
    private static void Push(IntPtr L, DG.Tweening.RotateMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x206CED0
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(DG.Tweening.RotateMode), L, pos);
    }

    // RVA: 0x206C82C
    private static int get_Fast(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.RotateMode.Fast);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206C8C8
    private static int get_FastBeyond360(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.RotateMode.FastBeyond360);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206C968
    private static int get_WorldAxisAdd(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.RotateMode.WorldAxisAdd);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206CA08
    private static int get_LocalAxisAdd(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.RotateMode.LocalAxisAdd);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206CAA8
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            DG.Tweening.RotateMode e = (DG.Tweening.RotateMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206CF8C
    public DG_Tweening_RotateModeWrap() : base() { }
}
