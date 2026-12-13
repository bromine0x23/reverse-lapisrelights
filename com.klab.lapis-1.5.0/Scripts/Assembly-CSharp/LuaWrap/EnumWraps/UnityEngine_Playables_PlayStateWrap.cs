// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.Playables.PlayState
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_Playables_PlayStateWrap
{
    // RVA: 0x27BB01C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.Playables.PlayState));
        L.RegVar("Paused", get_Paused, null);
        L.RegVar("Playing", get_Playing, null);
        L.EndEnum();
        TypeTraits<UnityEngine.Playables.PlayState>.Check = CheckType;
        StackTraits<UnityEngine.Playables.PlayState>.Push = Push;
    }

    // RVA: 0x27BB250
    private static void Push(IntPtr L, UnityEngine.Playables.PlayState arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x27BB2EC
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.Playables.PlayState), L, pos);
    }

    // RVA: 0x27BAE10
    private static int get_Paused(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.PlayState.Paused);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BAEAC
    private static int get_Playing(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.PlayState.Playing);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BAF4C
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.Playables.PlayState e = (UnityEngine.Playables.PlayState)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BB3A8
    public UnityEngine_Playables_PlayStateWrap() : base() { }
}
