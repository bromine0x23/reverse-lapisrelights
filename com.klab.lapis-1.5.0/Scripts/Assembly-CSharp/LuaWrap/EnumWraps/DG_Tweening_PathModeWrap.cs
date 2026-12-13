// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：DG.Tweening.PathMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class DG_Tweening_PathModeWrap
{
    // RVA: 0x206BE70
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(DG.Tweening.PathMode));
        L.RegVar("Ignore", get_Ignore, null);
        L.RegVar("Full3D", get_Full3D, null);
        L.RegVar("TopDown2D", get_TopDown2D, null);
        L.RegVar("Sidescroller2D", get_Sidescroller2D, null);
        L.EndEnum();
        TypeTraits<DG.Tweening.PathMode>.Check = CheckType;
        StackTraits<DG.Tweening.PathMode>.Push = Push;
    }

    // RVA: 0x206C12C
    private static void Push(IntPtr L, DG.Tweening.PathMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x206C1C8
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(DG.Tweening.PathMode), L, pos);
    }

    // RVA: 0x206BB24
    private static int get_Ignore(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.PathMode.Ignore);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206BBC0
    private static int get_Full3D(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.PathMode.Full3D);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206BC60
    private static int get_TopDown2D(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.PathMode.TopDown2D);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206BD00
    private static int get_Sidescroller2D(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.PathMode.Sidescroller2D);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206BDA0
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            DG.Tweening.PathMode e = (DG.Tweening.PathMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206C284
    public DG_Tweening_PathModeWrap() : base() { }
}
