// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.QueueMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_QueueModeWrap
{
    // RVA: 0x23AF0BC
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.QueueMode));
        L.RegVar("CompleteOthers", get_CompleteOthers, null);
        L.RegVar("PlayNow", get_PlayNow, null);
        L.EndEnum();
        TypeTraits<UnityEngine.QueueMode>.Check = CheckType;
        StackTraits<UnityEngine.QueueMode>.Push = Push;
    }

    // RVA: 0x23AF2F0
    private static void Push(IntPtr L, UnityEngine.QueueMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x23AF38C
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.QueueMode), L, pos);
    }

    // RVA: 0x23AEEB0
    private static int get_CompleteOthers(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.QueueMode.CompleteOthers);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23AEF4C
    private static int get_PlayNow(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.QueueMode.PlayNow);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23AEFEC
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.QueueMode e = (UnityEngine.QueueMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x23AF448
    public UnityEngine_QueueModeWrap() : base() { }
}
