// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：DG.Tweening.Ease
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class DG_Tweening_EaseWrap
{
    // RVA: 0x206A77C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(DG.Tweening.Ease));
        L.RegVar("Unset", get_Unset, null);
        L.RegVar("Linear", get_Linear, null);
        L.RegVar("InSine", get_InSine, null);
        L.RegVar("OutSine", get_OutSine, null);
        L.RegVar("InOutSine", get_InOutSine, null);
        L.RegVar("InQuad", get_InQuad, null);
        L.RegVar("OutQuad", get_OutQuad, null);
        L.RegVar("InOutQuad", get_InOutQuad, null);
        L.RegVar("InCubic", get_InCubic, null);
        L.RegVar("OutCubic", get_OutCubic, null);
        L.RegVar("InOutCubic", get_InOutCubic, null);
        L.RegVar("InQuart", get_InQuart, null);
        L.RegVar("OutQuart", get_OutQuart, null);
        L.RegVar("InOutQuart", get_InOutQuart, null);
        L.RegVar("InQuint", get_InQuint, null);
        L.RegVar("OutQuint", get_OutQuint, null);
        L.RegVar("InOutQuint", get_InOutQuint, null);
        L.RegVar("InExpo", get_InExpo, null);
        L.RegVar("OutExpo", get_OutExpo, null);
        L.RegVar("InOutExpo", get_InOutExpo, null);
        L.RegVar("InCirc", get_InCirc, null);
        L.RegVar("OutCirc", get_OutCirc, null);
        L.RegVar("InOutCirc", get_InOutCirc, null);
        L.RegVar("InElastic", get_InElastic, null);
        L.RegVar("OutElastic", get_OutElastic, null);
        L.RegVar("InOutElastic", get_InOutElastic, null);
        L.RegVar("InBack", get_InBack, null);
        L.RegVar("OutBack", get_OutBack, null);
        L.RegVar("InOutBack", get_InOutBack, null);
        L.RegVar("InBounce", get_InBounce, null);
        L.RegVar("OutBounce", get_OutBounce, null);
        L.RegVar("InOutBounce", get_InOutBounce, null);
        L.RegVar("Flash", get_Flash, null);
        L.RegVar("InFlash", get_InFlash, null);
        L.RegVar("OutFlash", get_OutFlash, null);
        L.RegVar("InOutFlash", get_InOutFlash, null);
        L.RegVar("INTERNAL_Zero", get_INTERNAL_Zero, null);
        L.RegVar("INTERNAL_Custom", get_INTERNAL_Custom, null);
        L.EndEnum();
        TypeTraits<DG.Tweening.Ease>.Check = CheckType;
        StackTraits<DG.Tweening.Ease>.Push = Push;
    }

    // RVA: 0x206B340
    private static void Push(IntPtr L, DG.Tweening.Ease arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x206B3DC
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(DG.Tweening.Ease), L, pos);
    }

    // RVA: 0x2068EF0
    private static int get_Unset(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.Unset);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2068F8C
    private static int get_Linear(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.Linear);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206902C
    private static int get_InSine(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InSine);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20690CC
    private static int get_OutSine(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutSine);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206916C
    private static int get_InOutSine(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutSine);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206920C
    private static int get_InQuad(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InQuad);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20692AC
    private static int get_OutQuad(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutQuad);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206934C
    private static int get_InOutQuad(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutQuad);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20693EC
    private static int get_InCubic(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InCubic);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206948C
    private static int get_OutCubic(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutCubic);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206952C
    private static int get_InOutCubic(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutCubic);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20695CC
    private static int get_InQuart(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InQuart);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206966C
    private static int get_OutQuart(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutQuart);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206970C
    private static int get_InOutQuart(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutQuart);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20697AC
    private static int get_InQuint(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InQuint);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206984C
    private static int get_OutQuint(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutQuint);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20698EC
    private static int get_InOutQuint(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutQuint);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206998C
    private static int get_InExpo(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InExpo);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069A2C
    private static int get_OutExpo(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutExpo);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069ACC
    private static int get_InOutExpo(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutExpo);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069B6C
    private static int get_InCirc(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InCirc);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069C0C
    private static int get_OutCirc(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutCirc);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069CAC
    private static int get_InOutCirc(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutCirc);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069D4C
    private static int get_InElastic(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InElastic);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069DEC
    private static int get_OutElastic(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutElastic);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069E8C
    private static int get_InOutElastic(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutElastic);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069F2C
    private static int get_InBack(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InBack);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2069FCC
    private static int get_OutBack(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutBack);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A06C
    private static int get_InOutBack(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutBack);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A10C
    private static int get_InBounce(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InBounce);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A1AC
    private static int get_OutBounce(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutBounce);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A24C
    private static int get_InOutBounce(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutBounce);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A2EC
    private static int get_Flash(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.Flash);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A38C
    private static int get_InFlash(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InFlash);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A42C
    private static int get_OutFlash(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.OutFlash);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A4CC
    private static int get_InOutFlash(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.InOutFlash);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A56C
    private static int get_INTERNAL_Zero(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.INTERNAL_Zero);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A60C
    private static int get_INTERNAL_Custom(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DG.Tweening.Ease.INTERNAL_Custom);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206A6AC
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            DG.Tweening.Ease e = (DG.Tweening.Ease)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x206B498
    public DG_Tweening_EaseWrap() : base() { }
}
