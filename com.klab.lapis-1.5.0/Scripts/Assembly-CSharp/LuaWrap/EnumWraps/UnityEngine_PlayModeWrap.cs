// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.PlayMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_PlayModeWrap
{
    // RVA: 0x27B9C90
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.PlayMode));
        L.RegVar("StopSameLayer", get_StopSameLayer, null);
        L.RegVar("StopAll", get_StopAll, null);
        L.EndEnum();
        TypeTraits<UnityEngine.PlayMode>.Check = CheckType;
        StackTraits<UnityEngine.PlayMode>.Push = Push;
    }

    // RVA: 0x27B9EC4
    private static void Push(IntPtr L, UnityEngine.PlayMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x27B9F60
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.PlayMode), L, pos);
    }

    // RVA: 0x27B9A84
    private static int get_StopSameLayer(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.PlayMode.StopSameLayer);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27B9B20
    private static int get_StopAll(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.PlayMode.StopAll);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27B9BC0
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.PlayMode e = (UnityEngine.PlayMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA01C
    public UnityEngine_PlayModeWrap() : base() { }
}
