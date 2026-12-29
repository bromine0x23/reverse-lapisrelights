// Assembly-CSharp 1.5.0 — TypeDef 7606，IDA ARM64，默认构造 RVA: 0x162ED74
using System;
using LuaInterface;
using UnityEngine;

public class ARLiveDanceWrap
{
    // RVA: 0x162EA08
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ARLiveDance), typeof(MonoBehaviour), null);
        L.RegFunction("Play", Play);
        L.RegFunction("Stop", Stop);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("liveUtility", get_liveUtility, set_liveUtility);
        L.RegVar("rebinder", get_rebinder, set_rebinder);
        L.RegVar("SoundBank", get_SoundBank, set_SoundBank);
        L.RegVar("PlayEvent", get_PlayEvent, set_PlayEvent);
        L.EndClass();
    }

    // RVA: 0x162D6DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ((ARLiveDance)ToLua.CheckObject<ARLiveDance>(L, 1)).Play();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x162D860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ((ARLiveDance)ToLua.CheckObject<ARLiveDance>(L, 1)).Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x162D9E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var left = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var right = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, left == right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x162DC28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_liveUtility(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ARLiveDance)o).liveUtility);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index liveUtility on a nil value"); }
    }

    // RVA: 0x162DDC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rebinder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ARLiveDance)o).rebinder);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rebinder on a nil value"); }
    }

    // RVA: 0x162DF68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SoundBank(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((ARLiveDance)o).SoundBank);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SoundBank on a nil value"); }
    }

    // RVA: 0x162E12C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PlayEvent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((ARLiveDance)o).PlayEvent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PlayEvent on a nil value"); }
    }

    // RVA: 0x162E2F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_liveUtility(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARLiveDance)o).liveUtility = (LiveUtility)ToLua.CheckObject<LiveUtility>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index liveUtility on a nil value"); }
    }

    // RVA: 0x162E4D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rebinder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARLiveDance)o).rebinder = (SceneTimelineRebinder)ToLua.CheckObject<SceneTimelineRebinder>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rebinder on a nil value"); }
    }

    // RVA: 0x162E6C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SoundBank(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARLiveDance)o).SoundBank = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SoundBank on a nil value"); }
    }

    // RVA: 0x162E864
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PlayEvent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARLiveDance)o).PlayEvent = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PlayEvent on a nil value"); }
    }
}
