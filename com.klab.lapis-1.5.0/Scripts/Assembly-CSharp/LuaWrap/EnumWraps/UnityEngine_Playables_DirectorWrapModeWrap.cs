// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.Playables.DirectorWrapMode
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_Playables_DirectorWrapModeWrap
{
    // RVA: 0x27BAA38
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.Playables.DirectorWrapMode));
        L.RegVar("Hold", get_Hold, null);
        L.RegVar("Loop", get_Loop, null);
        L.RegVar("None", get_None, null);
        L.EndEnum();
        TypeTraits<UnityEngine.Playables.DirectorWrapMode>.Check = CheckType;
        StackTraits<UnityEngine.Playables.DirectorWrapMode>.Push = Push;
    }

    // RVA: 0x27BACB0
    private static void Push(IntPtr L, UnityEngine.Playables.DirectorWrapMode arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x27BAD4C
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.Playables.DirectorWrapMode), L, pos);
    }

    // RVA: 0x27BA78C
    private static int get_Hold(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.DirectorWrapMode.Hold);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA828
    private static int get_Loop(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.DirectorWrapMode.Loop);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA8C8
    private static int get_None(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.Playables.DirectorWrapMode.None);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BA968
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.Playables.DirectorWrapMode e = (UnityEngine.Playables.DirectorWrapMode)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x27BAE08
    public UnityEngine_Playables_DirectorWrapModeWrap() : base() { }
}
