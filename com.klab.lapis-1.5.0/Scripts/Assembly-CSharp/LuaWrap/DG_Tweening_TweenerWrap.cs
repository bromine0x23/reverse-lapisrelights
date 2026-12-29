using System;
using LuaInterface;
using DG.Tweening;
using UnityEngine;

public class DG_Tweening_TweenerWrap
{
    // RVA: 0x12CD3D4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Tweener), typeof(Tween), null);
        L.RegFunction("ChangeStartValue", ChangeStartValue);
        L.RegFunction("ChangeEndValue", ChangeEndValue);
        L.RegFunction("ChangeValues", ChangeValues);
        L.RegFunction("SetSpeedBased", SetSpeedBased);
        L.RegFunction("SetRelative", SetRelative);
        L.RegFunction("SetDelay", SetDelay);
        L.RegFunction("From", From);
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

    // RVA: 0x12C8780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeStartValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeStartValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeStartValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.ChangeStartValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12C8B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeEndValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeEndValue(ToLua.ToVarObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeEndValue(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<bool>(L, 3))
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeEndValue(ToLua.ToVarObject(L, 2), LuaDLL.lua_toboolean(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.ChangeEndValue");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12C91D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValues(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.ChangeValues(ToLua.ToVarObject(L, 2), ToLua.ToVarObject(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.ChangeValues");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12C95B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSpeedBased(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetSpeedBased(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetSpeedBased());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetSpeedBased");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12C98B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRelative(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetRelative(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetRelative());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetRelative");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12C9BAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDelay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.SetDelay((float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12C9D98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int From(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.From(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.From());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.From");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CA094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAs(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<Tween, TweenParams>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetAs((TweenParams)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, Tween>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetAs((Tween)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetAs");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CA488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnWaypointChange(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnWaypointChange((TweenCallback<int>)ToLua.CheckDelegate<TweenCallback<int>>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CA680
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnKill(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnKill((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CA878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnComplete((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CAA70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnStepComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnStepComplete((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CAC68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnUpdate((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CAE60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnRewind((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CB058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnPause((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CB250
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnPlay((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CB448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnStart(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.OnStart((TweenCallback)ToLua.CheckDelegate<TweenCallback>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CB640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetUpdate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetUpdate((UpdateType)ToLua.CheckObject(L, 2, typeof(UpdateType)), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, bool>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetUpdate(LuaDLL.lua_toboolean(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, UpdateType>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetUpdate((UpdateType)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetUpdate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CBB78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRecyclable(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetRecyclable(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetRecyclable());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetRecyclable");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CBE74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEase(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetEase((Ease)ToLua.CheckObject(L, 2, typeof(Ease)), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetEase((Ease)ToLua.CheckObject(L, 2, typeof(Ease)), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, EaseFunction>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetEase((EaseFunction)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, AnimationCurve>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetEase((AnimationCurve)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, Ease>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetEase((Ease)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetEase");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CC6AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLoops(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetLoops((int)LuaDLL.luaL_checknumber(L, 2), (LoopType)ToLua.CheckObject(L, 3, typeof(LoopType))));
                return 1;
            }
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetLoops((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetLoops");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CCA7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
            ToLua.PushObject(L, tween.SetTarget(ToLua.ToVarObject(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CCC48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetId(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<Tween, int>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetId((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, string>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetId(ToLua.ToString(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Tween, object>(L, 1))
            {
                var tween = (Tweener)ToLua.ToObject(L, 1);
                ToLua.PushObject(L, tween.SetId(ToLua.ToVarObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetId");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CD0D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAutoKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetAutoKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var tween = (Tweener)ToLua.CheckObject<Tweener>(L, 1);
                ToLua.PushObject(L, tween.SetAutoKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: DG.Tweening.Tweener.SetAutoKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x12CDAE0
    public DG_Tweening_TweenerWrap() { }
}
