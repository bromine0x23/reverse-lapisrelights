// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.Playables.DirectorUpdateMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_Playables_DirectorUpdateModeWrap
{
    // RVA: 0x27BA370
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.Playables.DirectorUpdateMode));
        L.RegVar("DSPClock", get_DSPClock, null);
        L.RegVar("GameTime", get_GameTime, null);
        L.RegVar("UnscaledGameTime", get_UnscaledGameTime, null);
        L.RegVar("Manual", get_Manual, null);
        L.EndEnum();
        TypeTraits<UnityEngine.Playables.DirectorUpdateMode>.Check = CheckType;
        StackTraits<UnityEngine.Playables.DirectorUpdateMode>.Push = Push;
    }

    // RVA: 0x27BA62C
    private static void Push(IntPtr L, UnityEngine.Playables.DirectorUpdateMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x27BA6C8
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.Playables.DirectorUpdateMode), L, pos);
    }

    // RVA: 0x27BA024
    private static int get_DSPClock(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.DirectorUpdateMode.DSPClock);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA0C0
    private static int get_GameTime(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.DirectorUpdateMode.GameTime);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA160
    private static int get_UnscaledGameTime(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.DirectorUpdateMode.UnscaledGameTime);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA200
    private static int get_Manual(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.DirectorUpdateMode.Manual);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA2A0
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.Playables.DirectorUpdateMode e = (UnityEngine.Playables.DirectorUpdateMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA784
    public UnityEngine_Playables_DirectorUpdateModeWrap() : base() { }
}
