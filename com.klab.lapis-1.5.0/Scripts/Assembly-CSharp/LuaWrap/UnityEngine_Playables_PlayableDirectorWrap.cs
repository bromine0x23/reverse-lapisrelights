using System;
using LuaInterface;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Playables;

public class UnityEngine_Playables_PlayableDirectorWrap
{
    // RVA: 0x27BFC48
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(PlayableDirector), typeof(Behaviour), null);
        L.RegFunction("DeferredEvaluate", DeferredEvaluate);
        L.RegFunction("Play", Play);
        L.RegFunction("SetGenericBinding", SetGenericBinding);
        L.RegFunction("Evaluate", Evaluate);
        L.RegFunction("Stop", Stop);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Resume", Resume);
        L.RegFunction("RebuildGraph", RebuildGraph);
        L.RegFunction("ClearReferenceValue", ClearReferenceValue);
        L.RegFunction("SetReferenceValue", SetReferenceValue);
        L.RegFunction("GetReferenceValue", GetReferenceValue);
        L.RegFunction("GetGenericBinding", GetGenericBinding);
        L.RegFunction("ClearGenericBinding", ClearGenericBinding);
        L.RegFunction("RebindPlayableGraphOutputs", RebindPlayableGraphOutputs);
        L.RegFunction("New", _CreateUnityEngine_Playables_PlayableDirector);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("state", get_state, null);
        L.RegVar("extrapolationMode", get_extrapolationMode, set_extrapolationMode);
        L.RegVar("playableAsset", get_playableAsset, set_playableAsset);
        L.RegVar("playableGraph", get_playableGraph, null);
        L.RegVar("playOnAwake", get_playOnAwake, set_playOnAwake);
        L.RegVar("timeUpdateMode", get_timeUpdateMode, set_timeUpdateMode);
        L.RegVar("time", get_time, set_time);
        L.RegVar("initialTime", get_initialTime, set_initialTime);
        L.RegVar("duration", get_duration, null);
        L.RegVar("played", get_played, set_played);
        L.RegVar("paused", get_paused, set_paused);
        L.RegVar("stopped", get_stopped, set_stopped);
        L.EndClass();
    }

    // RVA: 0x27BB3B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Playables_PlayableDirector(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Playables.PlayableDirector.New");
            ToLua.Push(L, new PlayableDirector());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BB568
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeferredEvaluate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.DeferredEvaluate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BB6F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
                target.Play((PlayableAsset)ToLua.CheckObject<PlayableAsset>(L, 2), (DirectorWrapMode)ToLua.CheckObject(L, 3, typeof(DirectorWrapMode)));
                return 0;
            }
            if (count == 2)
            {
                PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
                target.Play((PlayableAsset)ToLua.CheckObject<PlayableAsset>(L, 2));
                return 0;
            }
            if (count == 1)
            {
                PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
                target.Play();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Playables.PlayableDirector.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BBB80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGenericBinding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.SetGenericBinding((Object)ToLua.CheckObject<Object>(L, 2), (Object)ToLua.CheckObject<Object>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BBDD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Evaluate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.Evaluate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BBF60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BC0E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.Pause();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BC270
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Resume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.Resume();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BC3F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RebuildGraph(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.RebuildGraph();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BC580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearReferenceValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.ClearReferenceValue(StackTraits<PropertyName>.Check(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BC770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetReferenceValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.SetReferenceValue(StackTraits<PropertyName>.Check(L, 2), (Object)ToLua.CheckObject<Object>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BC9C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetReferenceValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            Object value = target.GetReferenceValue(StackTraits<PropertyName>.Check(L, 2), out bool output);
            ToLua.Push(L, value);
            LuaDLL.lua_pushboolean(L, output);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BCC08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGenericBinding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            ToLua.Push(L, target.GetGenericBinding((Object)ToLua.CheckObject<Object>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BCE1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearGenericBinding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.ClearGenericBinding((Object)ToLua.CheckObject<Object>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BD018
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RebindPlayableGraphOutputs(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 1);
            target.RebindPlayableGraphOutputs();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BD1A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BD3E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_state(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PlayableDirector)obj).state);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index state on a nil value"); }
    }

    // RVA: 0x27BD5B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_extrapolationMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PlayableDirector)obj).extrapolationMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index extrapolationMode on a nil value"); }
    }

    // RVA: 0x27BD77C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playableAsset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PlayableDirector)obj).playableAsset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playableAsset on a nil value"); }
    }

    // RVA: 0x27BD92C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playableGraph(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((PlayableDirector)obj).playableGraph);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playableGraph on a nil value"); }
    }

    // RVA: 0x27BDAF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playOnAwake(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((PlayableDirector)obj).playOnAwake);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x27BDCC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeUpdateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((PlayableDirector)obj).timeUpdateMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeUpdateMode on a nil value"); }
    }

    // RVA: 0x27BDE90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((PlayableDirector)obj).time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x27BE070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_initialTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((PlayableDirector)obj).initialTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialTime on a nil value"); }
    }

    // RVA: 0x27BE250
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_duration(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((PlayableDirector)obj).duration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x27BE430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_played(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(Action<PlayableDirector>)));
        return 1;
    }

    // RVA: 0x27BE50C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_paused(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(Action<PlayableDirector>)));
        return 1;
    }

    // RVA: 0x27BE5E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stopped(IntPtr L)
    {
        ToLua.Push(L, new EventObject(typeof(Action<PlayableDirector>)));
        return 1;
    }

    // RVA: 0x27BE6C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_extrapolationMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((PlayableDirector)obj).extrapolationMode = (DirectorWrapMode)ToLua.CheckObject(L, 2, typeof(DirectorWrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index extrapolationMode on a nil value"); }
    }

    // RVA: 0x27BE8E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playableAsset(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((PlayableDirector)obj).playableAsset = (PlayableAsset)ToLua.CheckObject<PlayableAsset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playableAsset on a nil value"); }
    }

    // RVA: 0x27BEAE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playOnAwake(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((PlayableDirector)obj).playOnAwake = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x27BECB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeUpdateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((PlayableDirector)obj).timeUpdateMode = (DirectorUpdateMode)ToLua.CheckObject(L, 2, typeof(DirectorUpdateMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeUpdateMode on a nil value"); }
    }

    // RVA: 0x27BEEDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((PlayableDirector)obj).time = LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x27BF0AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_initialTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((PlayableDirector)obj).initialTime = LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index initialTime on a nil value"); }
    }

    // RVA: 0x27BF27C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_played(IntPtr L)
    {
        try
        {
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject(L, 1, typeof(PlayableDirector));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Playables.PlayableDirector.played' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Playables.PlayableDirector'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.played += (Action<PlayableDirector>)ev.func;
            else if (ev.op == EventOp.Sub)
                target.played -= (Action<PlayableDirector>)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BF5C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_paused(IntPtr L)
    {
        try
        {
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject(L, 1, typeof(PlayableDirector));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Playables.PlayableDirector.paused' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Playables.PlayableDirector'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.paused += (Action<PlayableDirector>)ev.func;
            else if (ev.op == EventOp.Sub)
                target.paused -= (Action<PlayableDirector>)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27BF904
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stopped(IntPtr L)
    {
        try
        {
            PlayableDirector target = (PlayableDirector)ToLua.CheckObject(L, 1, typeof(PlayableDirector));
            if (LuaDLL.lua_isuserdata(L, 2) == 0)
                return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Playables.PlayableDirector.stopped' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Playables.PlayableDirector'");
            EventObject ev = (EventObject)ToLua.ToObject(L, 2);
            if (ev.op == EventOp.Add)
                target.stopped += (Action<PlayableDirector>)ev.func;
            else if (ev.op == EventOp.Sub)
                target.stopped -= (Action<PlayableDirector>)ev.func;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27C05C8
    public UnityEngine_Playables_PlayableDirectorWrap() { }
}
