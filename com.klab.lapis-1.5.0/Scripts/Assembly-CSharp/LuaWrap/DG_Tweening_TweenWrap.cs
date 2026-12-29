using System;
using LuaInterface;
using DG.Tweening;

public class DG_Tweening_TweenWrap
{
    // RVA: 0x207B30C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Tween), typeof(object), null);
        L.RegFunction("PathLength", PathLength);
        L.RegFunction("PathGetDrawPoints", PathGetDrawPoints);
        L.RegFunction("PathGetPoint", PathGetPoint);
        L.RegFunction("Loops", Loops);
        L.RegFunction("IsPlaying", IsPlaying);
        L.RegFunction("IsInitialized", IsInitialized);
        L.RegFunction("IsComplete", IsComplete);
        L.RegFunction("IsBackwards", IsBackwards);
        L.RegFunction("IsActive", IsActive);
        L.RegFunction("ElapsedDirectionalPercentage", ElapsedDirectionalPercentage);
        L.RegFunction("ElapsedPercentage", ElapsedPercentage);
        L.RegFunction("Elapsed", Elapsed);
        L.RegFunction("Duration", Duration);
        L.RegFunction("Delay", Delay);
        L.RegFunction("CompletedLoops", CompletedLoops);
        L.RegFunction("WaitForStart", WaitForStart);
        L.RegFunction("WaitForPosition", WaitForPosition);
        L.RegFunction("WaitForElapsedLoops", WaitForElapsedLoops);
        L.RegFunction("WaitForKill", WaitForKill);
        L.RegFunction("WaitForRewind", WaitForRewind);
        L.RegFunction("WaitForCompletion", WaitForCompletion);
        L.RegFunction("GotoWaypoint", GotoWaypoint);
        L.RegFunction("TogglePause", TogglePause);
        L.RegFunction("SmoothRewind", SmoothRewind);
        L.RegFunction("Rewind", Rewind);
        L.RegFunction("Restart", Restart);
        L.RegFunction("PlayForward", PlayForward);
        L.RegFunction("PlayBackwards", PlayBackwards);
        L.RegFunction("Play", Play);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Kill", Kill);
        L.RegFunction("Goto", Goto);
        L.RegFunction("ForceInit", ForceInit);
        L.RegFunction("Flip", Flip);
        L.RegFunction("Complete", Complete);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("timeScale", get_timeScale, set_timeScale);
        L.RegVar("isBackwards", get_isBackwards, set_isBackwards);
        L.RegVar("id", get_id, set_id);
        L.RegVar("stringId", get_stringId, set_stringId);
        L.RegVar("intId", get_intId, set_intId);
        L.RegVar("target", get_target, set_target);
        L.RegVar("onPlay", get_onPlay, set_onPlay);
        L.RegVar("onPause", get_onPause, set_onPause);
        L.RegVar("onRewind", get_onRewind, set_onRewind);
        L.RegVar("onUpdate", get_onUpdate, set_onUpdate);
        L.RegVar("onStepComplete", get_onStepComplete, set_onStepComplete);
        L.RegVar("onComplete", get_onComplete, set_onComplete);
        L.RegVar("onKill", get_onKill, set_onKill);
        L.RegVar("onWaypointChange", get_onWaypointChange, set_onWaypointChange);
        L.RegVar("easeOvershootOrAmplitude", get_easeOvershootOrAmplitude, set_easeOvershootOrAmplitude);
        L.RegVar("easePeriod", get_easePeriod, set_easePeriod);
        L.RegVar("isRelative", get_isRelative, null);
        L.RegVar("active", get_active, null);
        L.RegVar("fullPosition", get_fullPosition, set_fullPosition);
        L.RegVar("playedOnce", get_playedOnce, null);
        L.RegVar("position", get_position, null);
        L.EndClass();
    }

    // RVA: 0x2072824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PathLength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushnumber(L, tween.PathLength());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20729F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PathGetDrawPoints(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                ToLua.Push(L, tween.PathGetDrawPoints((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                ToLua.Push(L, tween.PathGetDrawPoints());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.PathGetDrawPoints");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2072CE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PathGetPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.Push(L, tween.PathGetPoint((float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2072EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Loops(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushinteger(L, tween.Loops());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2073080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsPlaying(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushboolean(L, tween.IsPlaying());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2073240
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsInitialized(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushboolean(L, tween.IsInitialized());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2073400
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushboolean(L, tween.IsComplete());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20735C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushboolean(L, tween.IsBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2073780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsActive(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushboolean(L, tween.IsActive());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2073940
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ElapsedDirectionalPercentage(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushnumber(L, tween.ElapsedDirectionalPercentage());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2073B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ElapsedPercentage(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                LuaDLL.lua_pushnumber(L, tween.ElapsedPercentage(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                LuaDLL.lua_pushnumber(L, tween.ElapsedPercentage());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.ElapsedPercentage");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2073E24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Elapsed(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                LuaDLL.lua_pushnumber(L, tween.Elapsed(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                LuaDLL.lua_pushnumber(L, tween.Elapsed());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.Elapsed");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207413C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Duration(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                LuaDLL.lua_pushnumber(L, tween.Duration(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                LuaDLL.lua_pushnumber(L, tween.Duration());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.Duration");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2074454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Delay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushnumber(L, tween.Delay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2074620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompletedLoops(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            LuaDLL.lua_pushinteger(L, tween.CompletedLoops());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20747E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForStart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushSealed(L, tween.WaitForStart());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2074984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushObject(L, tween.WaitForPosition((float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2074B68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForElapsedLoops(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushObject(L, tween.WaitForElapsedLoops((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2074D4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForKill(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushObject(L, tween.WaitForKill());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2074EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushObject(L, tween.WaitForRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2075084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WaitForCompletion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushObject(L, tween.WaitForCompletion());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2075220
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GotoWaypoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.GotoWaypoint((int)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.GotoWaypoint((int)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.GotoWaypoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2075554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            tween.TogglePause();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20756D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            tween.SmoothRewind();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207585C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Rewind(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Rewind();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.Rewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2075B20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Restart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Restart(LuaDLL.luaL_checkboolean(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Restart(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Restart();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.Restart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2075ED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            tween.PlayForward();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2076058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            tween.PlayBackwards();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20761DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushObject(L, tween.Play());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2076380
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            ToLua.PushObject(L, tween.Pause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2076524
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Kill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Kill(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Kill();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.Kill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20767EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Goto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Goto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Goto((float)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.Goto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2076B20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceInit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            tween.ForceInit();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2076CA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Flip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
            tween.Flip();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2076E28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Complete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Complete(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                var tween = (Tween)ToLua.CheckObject<Tween>(L, 1);
                tween.Complete();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tween.Complete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20770E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_timeScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Tween)obj).timeScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeScale on a nil value"); }
    }

    // RVA: 0x20772B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isBackwards(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Tween)obj).isBackwards);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isBackwards on a nil value"); }
    }

    // RVA: 0x2077480
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_id(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).id);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index id on a nil value"); }
    }

    // RVA: 0x2077620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stringId(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((Tween)obj).stringId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stringId on a nil value"); }
    }

    // RVA: 0x20777E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_intId(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Tween)obj).intId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index intId on a nil value"); }
    }

    // RVA: 0x20779A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_target(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).target);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index target on a nil value"); }
    }

    // RVA: 0x2077B48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onPlay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onPlay);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onPlay on a nil value"); }
    }

    // RVA: 0x2077CE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onPause(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onPause);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onPause on a nil value"); }
    }

    // RVA: 0x2077E88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onRewind(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onRewind);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onRewind on a nil value"); }
    }

    // RVA: 0x2078028
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onUpdate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onUpdate);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onUpdate on a nil value"); }
    }

    // RVA: 0x20781C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onStepComplete(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onStepComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onStepComplete on a nil value"); }
    }

    // RVA: 0x2078368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onComplete(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onComplete);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onComplete on a nil value"); }
    }

    // RVA: 0x2078508
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onKill(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onKill);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onKill on a nil value"); }
    }

    // RVA: 0x20786A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onWaypointChange(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Tween)obj).onWaypointChange);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onWaypointChange on a nil value"); }
    }

    // RVA: 0x2078848
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_easeOvershootOrAmplitude(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Tween)obj).easeOvershootOrAmplitude);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index easeOvershootOrAmplitude on a nil value"); }
    }

    // RVA: 0x2078A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_easePeriod(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Tween)obj).easePeriod);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index easePeriod on a nil value"); }
    }

    // RVA: 0x2078BE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isRelative(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Tween)obj).isRelative);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isRelative on a nil value"); }
    }

    // RVA: 0x2078DB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_active(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Tween)obj).active);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index active on a nil value"); }
    }

    // RVA: 0x2078F78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fullPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Tween)obj).fullPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fullPosition on a nil value"); }
    }

    // RVA: 0x2079158
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playedOnce(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Tween)obj).playedOnce);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playedOnce on a nil value"); }
    }

    // RVA: 0x2079320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_position(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Tween)obj).position);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index position on a nil value"); }
    }

    // RVA: 0x20794F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_timeScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).timeScale = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index timeScale on a nil value"); }
    }

    // RVA: 0x20796BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isBackwards(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).isBackwards = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isBackwards on a nil value"); }
    }

    // RVA: 0x2079888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_id(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).id = ToLua.ToVarObject(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index id on a nil value"); }
    }

    // RVA: 0x2079A2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stringId(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).stringId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stringId on a nil value"); }
    }

    // RVA: 0x2079BD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_intId(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).intId = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index intId on a nil value"); }
    }

    // RVA: 0x2079D9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_target(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).target = ToLua.ToVarObject(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index target on a nil value"); }
    }

    // RVA: 0x2079F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onPlay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onPlay = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onPlay on a nil value"); }
    }

    // RVA: 0x207A10C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onPause(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onPause = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onPause on a nil value"); }
    }

    // RVA: 0x207A2D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onRewind(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onRewind = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onRewind on a nil value"); }
    }

    // RVA: 0x207A4A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onUpdate(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onUpdate = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onUpdate on a nil value"); }
    }

    // RVA: 0x207A670
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onStepComplete(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onStepComplete = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onStepComplete on a nil value"); }
    }

    // RVA: 0x207A83C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onComplete(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onComplete = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onComplete on a nil value"); }
    }

    // RVA: 0x207AA08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onKill(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onKill = (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onKill on a nil value"); }
    }

    // RVA: 0x207ABD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onWaypointChange(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).onWaypointChange = (TweenCallback<int>)ToLua.CheckDelegate<TweenCallback<int>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index onWaypointChange on a nil value"); }
    }

    // RVA: 0x207ADA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_easeOvershootOrAmplitude(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).easeOvershootOrAmplitude = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index easeOvershootOrAmplitude on a nil value"); }
    }

    // RVA: 0x207AF6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_easePeriod(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).easePeriod = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index easePeriod on a nil value"); }
    }

    // RVA: 0x207B138
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fullPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Tween)obj).fullPosition = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fullPosition on a nil value"); }
    }

    // RVA: 0x207C4D0
    public DG_Tweening_TweenWrap() { }
}
