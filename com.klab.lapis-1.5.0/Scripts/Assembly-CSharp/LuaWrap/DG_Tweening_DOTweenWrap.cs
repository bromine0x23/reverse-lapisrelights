using System;
using LuaInterface;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

public class DG_Tweening_DOTweenWrap
{
    // RVA: 0x2067C18
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(DOTween), typeof(object), null);
        L.RegFunction("Init", Init);
        L.RegFunction("SetTweensCapacity", SetTweensCapacity);
        L.RegFunction("Clear", Clear);
        L.RegFunction("ClearCachedTweens", ClearCachedTweens);
        L.RegFunction("Validate", Validate);
        L.RegFunction("ManualUpdate", ManualUpdate);
        L.RegFunction("To", To);
        L.RegFunction("ToAxis", ToAxis);
        L.RegFunction("ToAlpha", ToAlpha);
        L.RegFunction("Punch", Punch);
        L.RegFunction("Shake", Shake);
        L.RegFunction("ToArray", ToArray);
        L.RegFunction("Sequence", Sequence);
        L.RegFunction("CompleteAll", CompleteAll);
        L.RegFunction("Complete", Complete);
        L.RegFunction("FlipAll", FlipAll);
        L.RegFunction("Flip", Flip);
        L.RegFunction("GotoAll", GotoAll);
        L.RegFunction("Goto", Goto);
        L.RegFunction("KillAll", KillAll);
        L.RegFunction("Kill", Kill);
        L.RegFunction("PauseAll", PauseAll);
        L.RegFunction("Pause", Pause);
        L.RegFunction("PlayAll", PlayAll);
        L.RegFunction("Play", Play);
        L.RegFunction("PlayBackwardsAll", PlayBackwardsAll);
        L.RegFunction("PlayBackwards", PlayBackwards);
        L.RegFunction("PlayForwardAll", PlayForwardAll);
        L.RegFunction("PlayForward", PlayForward);
        L.RegFunction("RestartAll", RestartAll);
        L.RegFunction("Restart", Restart);
        L.RegFunction("RewindAll", RewindAll);
        L.RegFunction("Rewind", Rewind);
        L.RegFunction("SmoothRewindAll", SmoothRewindAll);
        L.RegFunction("SmoothRewind", SmoothRewind);
        L.RegFunction("TogglePauseAll", TogglePauseAll);
        L.RegFunction("TogglePause", TogglePause);
        L.RegFunction("IsTweening", IsTweening);
        L.RegFunction("TotalPlayingTweens", TotalPlayingTweens);
        L.RegFunction("PlayingTweens", PlayingTweens);
        L.RegFunction("PausedTweens", PausedTweens);
        L.RegFunction("TweensById", TweensById);
        L.RegFunction("TweensByTarget", TweensByTarget);
        L.RegFunction("New", _CreateDG_Tweening_DOTween);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Version", get_Version, null);
        L.RegVar("useSafeMode", get_useSafeMode, set_useSafeMode);
        L.RegVar("showUnityEditorReport", get_showUnityEditorReport, set_showUnityEditorReport);
        L.RegVar("timeScale", get_timeScale, set_timeScale);
        L.RegVar("useSmoothDeltaTime", get_useSmoothDeltaTime, set_useSmoothDeltaTime);
        L.RegVar("maxSmoothUnscaledTime", get_maxSmoothUnscaledTime, set_maxSmoothUnscaledTime);
        L.RegVar("drawGizmos", get_drawGizmos, set_drawGizmos);
        L.RegVar("defaultUpdateType", get_defaultUpdateType, set_defaultUpdateType);
        L.RegVar("defaultTimeScaleIndependent", get_defaultTimeScaleIndependent, set_defaultTimeScaleIndependent);
        L.RegVar("defaultAutoPlay", get_defaultAutoPlay, set_defaultAutoPlay);
        L.RegVar("defaultAutoKill", get_defaultAutoKill, set_defaultAutoKill);
        L.RegVar("defaultLoopType", get_defaultLoopType, set_defaultLoopType);
        L.RegVar("defaultRecyclable", get_defaultRecyclable, set_defaultRecyclable);
        L.RegVar("defaultEaseType", get_defaultEaseType, set_defaultEaseType);
        L.RegVar("defaultEaseOvershootOrAmplitude", get_defaultEaseOvershootOrAmplitude, set_defaultEaseOvershootOrAmplitude);
        L.RegVar("defaultEasePeriod", get_defaultEasePeriod, set_defaultEasePeriod);
        L.RegVar("logBehaviour", get_logBehaviour, set_logBehaviour);
        L.EndClass();
    }

    // RVA: 0x205B4F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateDG_Tweening_DOTween(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 0)
            {
                ToLua.PushObject(L, new DOTween());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: DG.Tweening.DOTween.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205B6B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                ToLua.PushObject(L, DOTween.Init(null, null, null));
                return 1;
            }
            if (count == 2)
            {
                ToLua.PushObject(L, DOTween.Init(ToLua.CheckNullable<bool>(L, 1), ToLua.CheckNullable<bool>(L, 2), null));
                return 1;
            }
            if (count == 3)
            {
                ToLua.PushObject(L, DOTween.Init(ToLua.CheckNullable<bool>(L, 1), ToLua.CheckNullable<bool>(L, 2), ToLua.CheckNullable<LogBehaviour>(L, 3)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.PushObject(L, DOTween.Init(ToLua.CheckNullable<bool>(L, 1), null, null));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Init");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205BAC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTweensCapacity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            DOTween.SetTweensCapacity((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205BC78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                DOTween.Clear(LuaDLL.luaL_checkboolean(L, 1));
                return 0;
            }
            if (count == 0)
            {
                DOTween.Clear();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Clear");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205BE7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearCachedTweens(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            DOTween.ClearCachedTweens();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205BFC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Validate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.Validate());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205C150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ManualUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            DOTween.ManualUpdate((float)LuaDLL.luaL_checknumber(L, 1), (float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205C308
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int To(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<DOSetter<float>, float, float, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOSetter<float>)ToLua.ToObject(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<float>, DOSetter<float>, float, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<float>)ToLua.ToObject(L, 1), (DOSetter<float>)ToLua.ToObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<double>, DOSetter<double>, double, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<double>)ToLua.ToObject(L, 1), (DOSetter<double>)ToLua.ToObject(L, 2), LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<int>, DOSetter<int>, int, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<int>)ToLua.ToObject(L, 1), (DOSetter<int>)ToLua.ToObject(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<uint>, DOSetter<uint>, uint, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<uint>)ToLua.ToObject(L, 1), (DOSetter<uint>)ToLua.ToObject(L, 2), (uint)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<long>, DOSetter<long>, long, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<long>)ToLua.ToObject(L, 1), (DOSetter<long>)ToLua.ToObject(L, 2), LuaDLL.tolua_toint64(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<ulong>, DOSetter<ulong>, ulong, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<ulong>)ToLua.ToObject(L, 1), (DOSetter<ulong>)ToLua.ToObject(L, 2), LuaDLL.tolua_touint64(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<string>, DOSetter<string>, string, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<string>)ToLua.ToObject(L, 1), (DOSetter<string>)ToLua.ToObject(L, 2), ToLua.ToString(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<Vector2>, DOSetter<Vector2>, Vector2, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<Vector2>)ToLua.ToObject(L, 1), (DOSetter<Vector2>)ToLua.ToObject(L, 2), ToLua.ToVector2(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<Vector3>, DOSetter<Vector3>, Vector3, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<Vector3>)ToLua.ToObject(L, 1), (DOSetter<Vector3>)ToLua.ToObject(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<Vector4>, DOSetter<Vector4>, Vector4, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<Vector4>)ToLua.ToObject(L, 1), (DOSetter<Vector4>)ToLua.ToObject(L, 2), ToLua.ToVector4(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<Quaternion>, DOSetter<Quaternion>, Vector3, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<Quaternion>)ToLua.ToObject(L, 1), (DOSetter<Quaternion>)ToLua.ToObject(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<Color>, DOSetter<Color>, Color, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<Color>)ToLua.ToObject(L, 1), (DOSetter<Color>)ToLua.ToObject(L, 2), ToLua.ToColor(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<Rect>, DOSetter<Rect>, Rect, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<Rect>)ToLua.ToObject(L, 1), (DOSetter<Rect>)ToLua.ToObject(L, 2), StackTraits<Rect>.To(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<DOGetter<RectOffset>, DOSetter<RectOffset>, RectOffset, float>(L, 1))
            {
                ToLua.PushObject(L, DOTween.To((DOGetter<RectOffset>)ToLua.ToObject(L, 1), (DOSetter<RectOffset>)ToLua.ToObject(L, 2), (RectOffset)ToLua.ToObject(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.To");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205DBB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToAxis(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                ToLua.PushObject(L, DOTween.ToAxis((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (AxisConstraint)ToLua.CheckObject(L, 5, typeof(AxisConstraint))));
                return 1;
            }
            if (count == 4)
            {
                ToLua.PushObject(L, DOTween.ToAxis((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.ToAxis");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205E06C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToAlpha(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ToLua.PushObject(L, DOTween.ToAlpha((DOGetter<Color>)ToLua.CheckDelegate<DOGetter<Color>>(L, 1), (DOSetter<Color>)ToLua.CheckDelegate<DOSetter<Color>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205E2CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Punch(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 6)
            {
                ToLua.PushObject(L, DOTween.Punch((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            if (count == 5)
            {
                ToLua.PushObject(L, DOTween.Punch((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                ToLua.PushObject(L, DOTween.Punch((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Punch");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205E8DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Shake(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 8)
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), LuaDLL.luaL_checkboolean(L, 7), LuaDLL.luaL_checkboolean(L, 8)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<float, int, float, bool>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6), LuaDLL.lua_toboolean(L, 7)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<float, int>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<float, int, float>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<float>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<Vector3, int, float, bool>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6), LuaDLL.lua_toboolean(L, 7)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, int>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, int, float>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3>(L, 4))
            {
                ToLua.PushObject(L, DOTween.Shake((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Shake");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205FBEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToArray(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ToLua.PushObject(L, DOTween.ToArray((DOGetter<Vector3>)ToLua.CheckDelegate<DOGetter<Vector3>>(L, 1), (DOSetter<Vector3>)ToLua.CheckDelegate<DOSetter<Vector3>>(L, 2), ToLua.CheckStructArray<Vector3>(L, 3), ToLua.CheckNumberArray<float>(L, 4)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205FE38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sequence(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ToLua.PushSealed(L, DOTween.Sequence());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x205FFA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompleteAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.CompleteAll(LuaDLL.luaL_checkboolean(L, 1)));
                return 1;
            }
            if (count == 0)
            {
                LuaDLL.lua_pushinteger(L, DOTween.CompleteAll());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.CompleteAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20601F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Complete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Complete(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Complete(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Complete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20604B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FlipAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.FlipAll());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2060640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Flip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, DOTween.Flip(ToLua.ToVarObject(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20607E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GotoAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.GotoAll((float)LuaDLL.luaL_checknumber(L, 1), LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.GotoAll((float)LuaDLL.luaL_checknumber(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.GotoAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2060A78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Goto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Goto(ToLua.ToVarObject(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Goto(ToLua.ToVarObject(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Goto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2060D88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int KillAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                LuaDLL.lua_pushinteger(L, DOTween.KillAll());
                return 1;
            }
            if (count == 1 && TypeChecker.CheckTypes<bool>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, DOTween.KillAll(LuaDLL.lua_toboolean(L, 1)));
                return 1;
            }
            if (TypeChecker.CheckTypes<bool>(L, 1) && TypeChecker.CheckParamsType<object>(L, 2, count - 1))
            {
                LuaDLL.lua_pushinteger(L, DOTween.KillAll(LuaDLL.lua_toboolean(L, 1), ToLua.ToParamsObject(L, 2, count - 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.KillAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2061158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Kill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Kill(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Kill(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Kill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2061420
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PauseAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.PauseAll());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20615A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, DOTween.Pause(ToLua.ToVarObject(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206174C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.PlayAll());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20618D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Play(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Play(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2061B98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayBackwardsAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.PlayBackwardsAll());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2061D20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayBackwards(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.PlayBackwards(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.PlayBackwards(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.PlayBackwards");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2061FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayForwardAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.PlayForwardAll());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206216C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayForward(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.PlayForward(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.PlayForward(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.PlayForward");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2062430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RestartAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.RestartAll(LuaDLL.luaL_checkboolean(L, 1)));
                return 1;
            }
            if (count == 0)
            {
                LuaDLL.lua_pushinteger(L, DOTween.RestartAll());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.RestartAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206267C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Restart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Restart(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool, float>(L, 2))
            {
                LuaDLL.lua_pushinteger(L, DOTween.Restart(ToLua.ToVarObject(L, 1), LuaDLL.lua_toboolean(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Restart(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2), LuaDLL.luaL_checkboolean(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<bool>(L, 2))
            {
                LuaDLL.lua_pushinteger(L, DOTween.Restart(ToLua.ToVarObject(L, 1), LuaDLL.lua_toboolean(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<object, bool>(L, 2))
            {
                LuaDLL.lua_pushinteger(L, DOTween.Restart(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<object>(L, 2))
            {
                LuaDLL.lua_pushinteger(L, DOTween.Restart(ToLua.ToVarObject(L, 1), ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Restart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2062DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RewindAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.RewindAll(LuaDLL.luaL_checkboolean(L, 1)));
                return 1;
            }
            if (count == 0)
            {
                LuaDLL.lua_pushinteger(L, DOTween.RewindAll());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.RewindAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206303C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Rewind(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushinteger(L, DOTween.Rewind(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.Rewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2063304
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SmoothRewindAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.SmoothRewindAll());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206348C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, DOTween.SmoothRewind(ToLua.ToVarObject(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2063630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TogglePauseAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.TogglePauseAll());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20637B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, DOTween.TogglePause(ToLua.ToVarObject(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206395C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsTweening(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushboolean(L, DOTween.IsTweening(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                LuaDLL.lua_pushboolean(L, DOTween.IsTweening(ToLua.ToVarObject(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.IsTweening");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2063C24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TotalPlayingTweens(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, DOTween.TotalPlayingTweens());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2063DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayingTweens(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                ToLua.PushSealed(L, DOTween.PlayingTweens((List<Tween>)ToLua.CheckObject(L, 1, typeof(List<Tween>))));
                return 1;
            }
            if (count == 0)
            {
                ToLua.PushSealed(L, DOTween.PlayingTweens(null));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.PlayingTweens");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206409C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PausedTweens(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                ToLua.PushSealed(L, DOTween.PausedTweens((List<Tween>)ToLua.CheckObject(L, 1, typeof(List<Tween>))));
                return 1;
            }
            if (count == 0)
            {
                ToLua.PushSealed(L, DOTween.PausedTweens(null));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.PausedTweens");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206438C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TweensById(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.PushSealed(L, DOTween.TweensById(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2), (List<Tween>)ToLua.CheckObject(L, 3, typeof(List<Tween>))));
                return 1;
            }
            if (count == 2)
            {
                ToLua.PushSealed(L, DOTween.TweensById(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2), null));
                return 1;
            }
            if (count == 1)
            {
                ToLua.PushSealed(L, DOTween.TweensById(ToLua.ToVarObject(L, 1), false, null));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.TweensById");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20647CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TweensByTarget(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.PushSealed(L, DOTween.TweensByTarget(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2), (List<Tween>)ToLua.CheckObject(L, 3, typeof(List<Tween>))));
                return 1;
            }
            if (count == 2)
            {
                ToLua.PushSealed(L, DOTween.TweensByTarget(ToLua.ToVarObject(L, 1), LuaDLL.luaL_checkboolean(L, 2), null));
                return 1;
            }
            if (count == 1)
            {
                ToLua.PushSealed(L, DOTween.TweensByTarget(ToLua.ToVarObject(L, 1), false, null));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.DOTween.TweensByTarget");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2064C0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Version(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DOTween.Version);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2064D64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useSafeMode(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DOTween.useSafeMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2064EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_showUnityEditorReport(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DOTween.showUnityEditorReport);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206501C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeScale(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, DOTween.timeScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useSmoothDeltaTime(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DOTween.useSmoothDeltaTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20652DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxSmoothUnscaledTime(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, DOTween.maxSmoothUnscaledTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_drawGizmos(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DOTween.drawGizmos);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206559C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultUpdateType(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DOTween.defaultUpdateType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultTimeScaleIndependent(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DOTween.defaultTimeScaleIndependent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultAutoPlay(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DOTween.defaultAutoPlay);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20659C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultAutoKill(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DOTween.defaultAutoKill);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065B24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultLoopType(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DOTween.defaultLoopType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065C8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultRecyclable(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DOTween.defaultRecyclable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065DE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultEaseType(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DOTween.defaultEaseType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2065F50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultEaseOvershootOrAmplitude(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, DOTween.defaultEaseOvershootOrAmplitude);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20660B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultEasePeriod(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, DOTween.defaultEasePeriod);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2066218
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_logBehaviour(IntPtr L)
    {
        try
        {
            ToLua.Push(L, DOTween.logBehaviour);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20663C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useSafeMode(IntPtr L)
    {
        try
        {
            DOTween.useSafeMode = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206651C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_showUnityEditorReport(IntPtr L)
    {
        try
        {
            DOTween.showUnityEditorReport = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2066678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeScale(IntPtr L)
    {
        try
        {
            DOTween.timeScale = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20667E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useSmoothDeltaTime(IntPtr L)
    {
        try
        {
            DOTween.useSmoothDeltaTime = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206693C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxSmoothUnscaledTime(IntPtr L)
    {
        try
        {
            DOTween.maxSmoothUnscaledTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2066AA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_drawGizmos(IntPtr L)
    {
        try
        {
            DOTween.drawGizmos = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2066C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultUpdateType(IntPtr L)
    {
        try
        {
            DOTween.defaultUpdateType = (UpdateType)ToLua.CheckObject(L, 2, typeof(UpdateType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2066DD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultTimeScaleIndependent(IntPtr L)
    {
        try
        {
            DOTween.defaultTimeScaleIndependent = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2066F34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultAutoPlay(IntPtr L)
    {
        try
        {
            DOTween.defaultAutoPlay = (AutoPlay)ToLua.CheckObject(L, 2, typeof(AutoPlay));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206710C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultAutoKill(IntPtr L)
    {
        try
        {
            DOTween.defaultAutoKill = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2067268
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultLoopType(IntPtr L)
    {
        try
        {
            DOTween.defaultLoopType = (LoopType)ToLua.CheckObject(L, 2, typeof(LoopType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2067440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultRecyclable(IntPtr L)
    {
        try
        {
            DOTween.defaultRecyclable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206759C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultEaseType(IntPtr L)
    {
        try
        {
            DOTween.defaultEaseType = (Ease)ToLua.CheckObject(L, 2, typeof(Ease));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2067774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultEaseOvershootOrAmplitude(IntPtr L)
    {
        try
        {
            DOTween.defaultEaseOvershootOrAmplitude = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20678DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultEasePeriod(IntPtr L)
    {
        try
        {
            DOTween.defaultEasePeriod = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2067A44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_logBehaviour(IntPtr L)
    {
        try
        {
            DOTween.logBehaviour = (LogBehaviour)ToLua.CheckObject(L, 2, typeof(LogBehaviour));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2068EE8
    public DG_Tweening_DOTweenWrap() { }
}
