using System;
using LuaInterface;
using DG.Tweening;
using UnityEngine;

public class DG_Tweening_SequenceWrap
{
    // RVA: 0x2071FD0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Sequence), typeof(Tween), null);
        L.RegFunction("SetSpeedBased", SetSpeedBased);
        L.RegFunction("SetRelative", SetRelative);
        L.RegFunction("SetDelay", SetDelay);
        L.RegFunction("InsertCallback", InsertCallback);
        L.RegFunction("PrependCallback", PrependCallback);
        L.RegFunction("AppendCallback", AppendCallback);
        L.RegFunction("PrependInterval", PrependInterval);
        L.RegFunction("AppendInterval", AppendInterval);
        L.RegFunction("Insert", Insert);
        L.RegFunction("Join", Join);
        L.RegFunction("Prepend", Prepend);
        L.RegFunction("Append", Append);
        L.RegFunction("SetAs", SetAs);
        L.RegFunction("OnWaypointChange", OnWaypointChange);
        L.RegFunction("OnKill", OnKill);
        L.RegFunction("OnComplete", OnComplete);
        L.RegFunction("OnStepComplete", OnStepComplete);
        L.RegFunction("OnUpdate", OnUpdate);
        L.RegFunction("OnRewind", OnRewind);
        L.RegFunction("OnPause", OnPause);
        L.RegFunction("OnPlay", OnPlay);
        L.RegFunction("OnStart", OnStart);
        L.RegFunction("SetUpdate", SetUpdate);
        L.RegFunction("SetRecyclable", SetRecyclable);
        L.RegFunction("SetEase", SetEase);
        L.RegFunction("SetLoops", SetLoops);
        L.RegFunction("SetTarget", SetTarget);
        L.RegFunction("SetId", SetId);
        L.RegFunction("SetAutoKill", SetAutoKill);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x206CF94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpeedBased(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetSpeedBased(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetSpeedBased());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetSpeedBased");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206D2D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRelative(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetRelative(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetRelative());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetRelative");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206D60C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDelay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.SetDelay((float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206D818
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InsertCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.InsertCallback((float)LuaDLL.luaL_checknumber(L, 2), (TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206DA7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PrependCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.PrependCallback((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206DC94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AppendCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.AppendCallback((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206DEAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PrependInterval(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.PrependInterval((float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206E0B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AppendInterval(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.AppendInterval((float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206E2C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Insert(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.Insert((float)LuaDLL.luaL_checknumber(L, 2), (Tween)ToLua.CheckObject<Tween>(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206E544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Join(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.Join((Tween)ToLua.CheckObject<Tween>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206E778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Prepend(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.Prepend((Tween)ToLua.CheckObject<Tween>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206E9AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Append(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushSealed(L, tween.Append((Tween)ToLua.CheckObject<Tween>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206EBE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAs(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<Tween, TweenParams>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetAs((TweenParams)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, Tween>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetAs((Tween)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetAs");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206EF9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnWaypointChange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnWaypointChange((TweenCallback<int>)ToLua.CheckDelegate<TweenCallback<int>>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206F1B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnKill(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnKill((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206F3CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnComplete((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206F5E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnStepComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnStepComplete((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206F7FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnUpdate((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206FA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnRewind((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206FC2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnPause((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x206FE44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnPlay((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207005C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnStart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.OnStart((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2070274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetUpdate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetUpdate((UpdateType)ToLua.CheckObject(L, 2, typeof(UpdateType)), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, bool>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetUpdate(LuaDLL.lua_toboolean(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, UpdateType>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetUpdate((UpdateType)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetUpdate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207076C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRecyclable(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetRecyclable(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetRecyclable());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetRecyclable");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2070AA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEase(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetEase((Ease)ToLua.CheckObject(L, 2, typeof(Ease)), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetEase((Ease)ToLua.CheckObject(L, 2, typeof(Ease)), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, EaseFunction>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetEase((EaseFunction)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, AnimationCurve>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetEase((AnimationCurve)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, Ease>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetEase((Ease)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetEase");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207127C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLoops(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetLoops((int)LuaDLL.luaL_checknumber(L, 2), (LoopType)ToLua.CheckObject(L, 3, typeof(LoopType))));
                return 1;
            }
            if (count == 2)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetLoops((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetLoops");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207166C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
            ToLua.PushObject(L, tween.SetTarget(ToLua.ToVarObject(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2071858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetId(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<Tween, int>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetId((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, string>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetId(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, object>(L, 1))
            {
                var tween = (Sequence)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetId(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetId");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2071C94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAutoKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetAutoKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Sequence)ToLua.CheckObject(L, 1, typeof(Sequence));
                ToLua.PushObject(L, tween.SetAutoKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Sequence.SetAutoKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x207281C
    public DG_Tweening_SequenceWrap() { }
}
