// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1948978
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Video;

public class ScenarioVideoWrap
{
    // RVA: 0x194865C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioVideo), typeof(UIView), null);
        L.RegFunction("Init", Init);
        L.RegFunction("Dispose", Dispose);
        L.RegFunction("Play", Play);
        L.RegFunction("Stop", Stop);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("player", get_player, set_player);
        L.RegVar("rt", get_rt, set_rt);
        L.EndClass();
    }

    // RVA: 0x19475DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioVideo obj = (ScenarioVideo)ToLua.CheckObject<ScenarioVideo>(L, 1);
            obj.Init();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1947790
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioVideo obj = (ScenarioVideo)ToLua.CheckObject<ScenarioVideo>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1947944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioVideo obj = (ScenarioVideo)ToLua.CheckObject<ScenarioVideo>(L, 1);
            VideoClip arg0 = (VideoClip)ToLua.CheckObject(L, 2, typeof(VideoClip));
            obj.Play(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1947B5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioVideo obj = (ScenarioVideo)ToLua.CheckObject<ScenarioVideo>(L, 1);
            obj.Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1947CE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1947F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_player(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((ScenarioVideo)o).player);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index player on a nil value"); }
    }

    // RVA: 0x19480CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ScenarioVideo)o).rt);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rt on a nil value"); }
    }

    // RVA: 0x194826C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_player(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioVideo)o).player = (VideoPlayer)ToLua.CheckObject(L, 2, typeof(VideoPlayer));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index player on a nil value"); }
    }

    // RVA: 0x1948474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rt(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioVideo)o).rt = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rt on a nil value"); }
    }
}
