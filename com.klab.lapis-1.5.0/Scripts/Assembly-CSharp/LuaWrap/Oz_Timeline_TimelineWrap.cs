using System;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;
using Oz.Timeline;
using UnityEngine;
using UnityEngine.Playables;

public class Oz_Timeline_TimelineWrap
{
    // RVA: 0x20AEA80
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Timeline), typeof(object), null);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("ClearGenericBinding", ClearGenericBinding);
        L.RegFunction("ClearReferenceValue", ClearReferenceValue);
        L.RegFunction("PlayableAssetVaild", PlayableAssetVaild);
        L.RegFunction("DeferredEvaluate", DeferredEvaluate);
        L.RegFunction("Evaluate", Evaluate);
        L.RegFunction("GetGenericBinding", GetGenericBinding);
        L.RegFunction("GetReferenceValue", GetReferenceValue);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Play", Play);
        L.RegFunction("RebuildGraph", RebuildGraph);
        L.RegFunction("Resume", Resume);
        L.RegFunction("SetGenericBinding", SetGenericBinding);
        L.RegFunction("SetReferenceValue", SetReferenceValue);
        L.RegFunction("Stop", Stop);
        L.RegFunction("Skip", Skip);
        L.RegFunction("MuteTrackByName", MuteTrackByName);
        L.RegFunction("New", _CreateOz_Timeline_Timeline);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("playableDirector", get_playableDirector, set_playableDirector);
        L.RegVar("gameObject", get_gameObject, set_gameObject);
        L.RegVar("state", get_state, null);
        L.RegVar("duration", get_duration, null);
        L.RegVar("time", get_time, set_time);
        L.RegVar("initialTime", get_initialTime, set_initialTime);
        L.RegVar("timeUpdateMode", get_timeUpdateMode, set_timeUpdateMode);
        L.RegVar("extrapolationMode", get_extrapolationMode, set_extrapolationMode);
        L.RegVar("playOnAwake", get_playOnAwake, set_playOnAwake);
        L.EndClass();
    }

    // RVA: 0x20AA24C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Timeline_Timeline(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Timeline.Timeline.New");
            var prefab = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
            ToLua.PushObject(L, new Timeline(prefab));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AA46C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                {
                    var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
                    timeline.Create();
                    return 0;
                }
                case 3:
                {
                    var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
                    timeline.Create((DirectorUpdateMode)ToLua.CheckObject(L, 2, typeof(DirectorUpdateMode)), (DirectorWrapMode)ToLua.CheckObject(L, 3, typeof(DirectorWrapMode)));
                    return 0;
                }
                case 4:
                {
                    var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
                    timeline.Create((DirectorUpdateMode)ToLua.CheckObject(L, 2, typeof(DirectorUpdateMode)), (DirectorWrapMode)ToLua.CheckObject(L, 3, typeof(DirectorWrapMode)), (float)LuaDLL.luaL_checknumber(L, 4));
                    return 0;
                }
                case 2:
                {
                    var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
                    timeline.Create((DirectorUpdateMode)ToLua.CheckObject(L, 2, typeof(DirectorUpdateMode)));
                    return 0;
                }
                default:
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Timeline.Timeline.Create");
            }
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AAB14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.Destroy();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AAC9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearGenericBinding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.ClearGenericBinding((UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AAE98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearReferenceValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.ClearReferenceValue(StackTraits<PropertyName>.Check(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AB088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayableAssetVaild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            LuaDLL.lua_pushboolean(L, timeline.PlayableAssetVaild());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AB24C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeferredEvaluate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.DeferredEvaluate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AB3D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Evaluate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.Evaluate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AB55C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGenericBinding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            ToLua.Push(L, timeline.GetGenericBinding((UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AB770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetReferenceValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            ToLua.Push(L, timeline.GetReferenceValue(StackTraits<PropertyName>.Check(L, 2), out bool valid));
            LuaDLL.lua_pushboolean(L, valid);
            return 2;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AB9B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.Pause();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20ABB3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 3:
                {
                    var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
                    timeline.Play((PlayableAsset)ToLua.CheckObject<PlayableAsset>(L, 2), (DirectorWrapMode)ToLua.CheckObject(L, 3, typeof(DirectorWrapMode)));
                    return 0;
                }
                case 2:
                {
                    var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
                    timeline.Play((PlayableAsset)ToLua.CheckObject<PlayableAsset>(L, 2));
                    return 0;
                }
                case 1:
                {
                    var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
                    timeline.Play();
                    return 0;
                }
                default:
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Timeline.Timeline.Play");
            }
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20ABFCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RebuildGraph(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.RebuildGraph();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AC154
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Resume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.Resume();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AC2DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetGenericBinding(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.SetGenericBinding((UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 2), (UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AC534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetReferenceValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.SetReferenceValue(StackTraits<PropertyName>.Check(L, 2), (UnityEngine.Object)ToLua.CheckObject<UnityEngine.Object>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AC788
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20AC910
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Skip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.Skip(ToLua.CheckLuaFunction(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20ACAC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MuteTrackByName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var timeline = (Timeline)ToLua.CheckObject<Timeline>(L, 1);
            timeline.MuteTrackByName(ToLua.CheckString(L, 2), LuaDLL.luaL_checkboolean(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20ACCB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playableDirector(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Timeline)o).playableDirector);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index playableDirector on a nil value"); }
    }

    // RVA: 0x20ACE54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Timeline)o).gameObject);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index gameObject on a nil value"); }
    }

    // RVA: 0x20ACFFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_state(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Timeline)o).state);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index state on a nil value"); }
    }

    // RVA: 0x20AD1C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_duration(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Timeline)o).duration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index duration on a nil value"); }
    }

    // RVA: 0x20AD3A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Timeline)o).time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index time on a nil value"); }
    }

    // RVA: 0x20AD588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_initialTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Timeline)o).initialTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index initialTime on a nil value"); }
    }

    // RVA: 0x20AD768
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeUpdateMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Timeline)o).timeUpdateMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index timeUpdateMode on a nil value"); }
    }

    // RVA: 0x20AD934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_extrapolationMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Timeline)o).extrapolationMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index extrapolationMode on a nil value"); }
    }

    // RVA: 0x20ADB00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playOnAwake(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Timeline)o).playOnAwake);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x20ADCD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playableDirector(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            PlayableDirector value = (PlayableDirector)ToLua.CheckObject<PlayableDirector>(L, 2);
            ((Timeline)o).playableDirector = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index playableDirector on a nil value"); }
    }

    // RVA: 0x20ADEBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_gameObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            GameObject value = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ((Timeline)o).gameObject = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index gameObject on a nil value"); }
    }

    // RVA: 0x20AE0C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_time(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            double value = LuaDLL.luaL_checknumber(L, 2);
            ((Timeline)o).time = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index time on a nil value"); }
    }

    // RVA: 0x20AE294
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_initialTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            double value = LuaDLL.luaL_checknumber(L, 2);
            ((Timeline)o).initialTime = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index initialTime on a nil value"); }
    }

    // RVA: 0x20AE464
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeUpdateMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            DirectorUpdateMode value = (DirectorUpdateMode)ToLua.CheckObject(L, 2, typeof(DirectorUpdateMode));
            ((Timeline)o).timeUpdateMode = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index timeUpdateMode on a nil value"); }
    }

    // RVA: 0x20AE688
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_extrapolationMode(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            DirectorWrapMode value = (DirectorWrapMode)ToLua.CheckObject(L, 2, typeof(DirectorWrapMode));
            ((Timeline)o).extrapolationMode = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index extrapolationMode on a nil value"); }
    }

    // RVA: 0x20AE8AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playOnAwake(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool value = LuaDLL.luaL_checkboolean(L, 2);
            ((Timeline)o).playOnAwake = value;
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index playOnAwake on a nil value"); }
    }

    // RVA: 0x20AF3AC
    public Oz_Timeline_TimelineWrap() { }
}
