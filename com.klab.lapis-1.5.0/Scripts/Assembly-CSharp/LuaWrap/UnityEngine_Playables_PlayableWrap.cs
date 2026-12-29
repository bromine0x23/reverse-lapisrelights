// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x27C1448
using System;
using LuaInterface;
using UnityEngine.Playables;

public class UnityEngine_Playables_PlayableWrap
{
    // RVA: 0x27C11D4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Playable), null, null);
        L.RegFunction("Create", Create);
        L.RegFunction("GetHandle", GetHandle);
        L.RegFunction("GetPlayableType", GetPlayableType);
        L.RegFunction("Equals", Equals);
        L.RegFunction("New", _CreateUnityEngine_Playables_Playable);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Null", get_Null, null);
        L.EndClass();
    }

    // RVA: 0x27C05D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Playables_Playable(IntPtr L)
    {
        try
        {
            ToLua.PushValue<Playable>(L, default(Playable));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C0650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 1)
            {
                PlayableGraph arg0 = StackTraits<PlayableGraph>.Check(L, 1);
                Playable ret = Playable.Create(arg0);
                ToLua.PushValue(L, ret);
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                PlayableGraph arg0 = StackTraits<PlayableGraph>.Check(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                Playable ret = Playable.Create(arg0, arg1);
                ToLua.PushValue(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Playables.Playable.Create");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C09BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHandle(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Playable obj = (Playable)ToLua.CheckObject(L, 1, typeof(Playable));
            PlayableHandle ret = obj.GetHandle();
            ToLua.PushValue(L, ret);
            ToLua.SetBack(L, 1, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C0BD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPlayableType(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Playable obj = (Playable)ToLua.CheckObject(L, 1, typeof(Playable));
            Type ret = obj.GetPlayableType();
            ToLua.Push(L, ret);
            ToLua.SetBack(L, 1, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C0DE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Playable obj = (Playable)ToLua.CheckObject(L, 1, typeof(Playable));
            Playable arg0 = StackTraits<Playable>.Check(L, 2);
            bool ret = obj.Equals(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            ToLua.SetBack(L, 1, obj);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C1070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Null(IntPtr L)
    {
        try
        {
            ToLua.PushValue(L, Playable.Null);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
