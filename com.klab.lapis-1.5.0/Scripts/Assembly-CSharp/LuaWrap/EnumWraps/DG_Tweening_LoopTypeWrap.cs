// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：DG.Tweening.LoopType
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class DG_Tweening_LoopTypeWrap
{
    // RVA: 0x206B74C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(DG.Tweening.LoopType));
        L.RegVar("Restart", get_Restart, null);
        L.RegVar("Yoyo", get_Yoyo, null);
        L.RegVar("Incremental", get_Incremental, null);
        L.EndEnum();
        TypeTraits<DG.Tweening.LoopType>.Check = CheckType;
        StackTraits<DG.Tweening.LoopType>.Push = Push;
    }

    // RVA: 0x206B9C4
    private static void Push(IntPtr L, DG.Tweening.LoopType arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x206BA60
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(DG.Tweening.LoopType), L, pos);
    }

    // RVA: 0x206B4A0
    private static int get_Restart(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.LoopType.Restart);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206B53C
    private static int get_Yoyo(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.LoopType.Yoyo);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206B5DC
    private static int get_Incremental(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.LoopType.Incremental);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206B67C
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            DG.Tweening.LoopType e = (DG.Tweening.LoopType)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206BB1C
    public DG_Tweening_LoopTypeWrap() : base() { }
}
