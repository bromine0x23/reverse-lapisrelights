// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：PlatfromLinkState
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class PlatfromLinkStateWrap
{
    // RVA: 0x15359AC
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(PlatfromLinkState));
        L.RegVar("Linked", get_Linked, null);
        L.RegVar("NotLinked", get_NotLinked, null);
        L.RegVar("NotConnected", get_NotConnected, null);
        L.RegVar("UnKnown", get_UnKnown, null);
        L.RegVar("ApiError", get_ApiError, null);
        L.EndEnum();
        TypeTraits<PlatfromLinkState>.Check = CheckType;
        StackTraits<PlatfromLinkState>.Push = Push;
    }

    // RVA: 0x1535CAC
    private static void Push(IntPtr L, PlatfromLinkState arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x1535D48
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(PlatfromLinkState), L, pos);
    }

    // RVA: 0x15355C0
    private static int get_Linked(IntPtr L)
    {
        try
        {
            ToLua.Push(L, PlatfromLinkState.Linked);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x153565C
    private static int get_NotLinked(IntPtr L)
    {
        try
        {
            ToLua.Push(L, PlatfromLinkState.NotLinked);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x15356FC
    private static int get_NotConnected(IntPtr L)
    {
        try
        {
            ToLua.Push(L, PlatfromLinkState.NotConnected);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x153579C
    private static int get_UnKnown(IntPtr L)
    {
        try
        {
            ToLua.Push(L, PlatfromLinkState.UnKnown);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x153583C
    private static int get_ApiError(IntPtr L)
    {
        try
        {
            ToLua.Push(L, PlatfromLinkState.ApiError);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x15358DC
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            PlatfromLinkState e = (PlatfromLinkState)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1535E04
    public PlatfromLinkStateWrap() : base() { }
}
