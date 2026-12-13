// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：DG.Tweening.PathType
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class DG_Tweening_PathTypeWrap
{
    // RVA: 0x206C498
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(DG.Tweening.PathType));
        L.RegVar("Linear", get_Linear, null);
        L.RegVar("CatmullRom", get_CatmullRom, null);
        L.EndEnum();
        TypeTraits<DG.Tweening.PathType>.Check = CheckType;
        StackTraits<DG.Tweening.PathType>.Push = Push;
    }

    // RVA: 0x206C6CC
    private static void Push(IntPtr L, DG.Tweening.PathType arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x206C768
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(DG.Tweening.PathType), L, pos);
    }

    // RVA: 0x206C28C
    private static int get_Linear(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.PathType.Linear);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206C328
    private static int get_CatmullRom(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.PathType.CatmullRom);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206C3C8
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            DG.Tweening.PathType e = (DG.Tweening.PathType)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206C824
    public DG_Tweening_PathTypeWrap() : base() { }
}
