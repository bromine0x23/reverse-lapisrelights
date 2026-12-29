using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_AnimationWrap
{
    // RVA: 0x1EF2D34
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Animation), typeof(Behaviour), null);
        L.RegFunction("Stop", Stop);
        L.RegFunction("Rewind", Rewind);
        L.RegFunction("Sample", Sample);
        L.RegFunction("IsPlaying", IsPlaying);
        L.RegFunction("get_Item", get_Item);
        L.RegFunction("Play", Play);
        L.RegFunction("CrossFade", CrossFade);
        L.RegFunction("Blend", Blend);
        L.RegFunction("CrossFadeQueued", CrossFadeQueued);
        L.RegFunction("PlayQueued", PlayQueued);
        L.RegFunction("AddClip", AddClip);
        L.RegFunction("RemoveClip", RemoveClip);
        L.RegFunction("GetClipCount", GetClipCount);
        L.RegFunction("SyncLayer", SyncLayer);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("GetClip", GetClip);
        L.RegFunction("New", _CreateUnityEngine_Animation);
        L.RegVar("this", _this, null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("clip", get_clip, set_clip);
        L.RegVar("playAutomatically", get_playAutomatically, set_playAutomatically);
        L.RegVar("wrapMode", get_wrapMode, set_wrapMode);
        L.RegVar("isPlaying", get_isPlaying, null);
        L.RegVar("animatePhysics", get_animatePhysics, set_animatePhysics);
        L.RegVar("cullingType", get_cullingType, set_cullingType);
        L.RegVar("localBounds", get_localBounds, set_localBounds);
        L.EndClass();
    }

    // RVA: 0x1EED580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Animation(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Animation.New");
            ToLua.PushSealed(L, new Animation());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EED740
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _get_this(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            ToLua.PushSealed(L, target[ToLua.CheckString(L, 2)]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EED934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _this(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushvalue(L, 1);
            LuaDLL.tolua_bindthis(L, _get_this, null);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEDA9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.Stop(ToLua.CheckString(L, 2));
                return 0;
            }
            if (count == 1)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.Stop();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.Stop");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEDD8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.Rewind(ToLua.CheckString(L, 2));
                return 0;
            }
            if (count == 1)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.Rewind();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.Rewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEE07C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sample(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            target.Sample();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEE224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsPlaying(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            LuaDLL.lua_pushboolean(L, target.IsPlaying(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEE434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Item(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            ToLua.PushSealed(L, target[ToLua.CheckString(L, 2)]);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEE628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                LuaDLL.lua_pushboolean(L, target.Play(ToLua.CheckString(L, 2), (PlayMode)ToLua.CheckObject(L, 3, typeof(PlayMode))));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<PlayMode>(L, 2))
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                LuaDLL.lua_pushboolean(L, target.Play((PlayMode)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                LuaDLL.lua_pushboolean(L, target.Play());
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                LuaDLL.lua_pushboolean(L, target.Play(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEECA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFade(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.CrossFade(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (PlayMode)ToLua.CheckObject(L, 4, typeof(PlayMode)));
                return 0;
            }
            if (count == 3)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.CrossFade(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.CrossFade(ToLua.CheckString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.CrossFade");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEF178
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Blend(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.Blend(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 3)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.Blend(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.Blend(ToLua.CheckString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.Blend");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEF600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeQueued(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                ToLua.PushSealed(L, target.CrossFadeQueued(ToLua.CheckString(L, 2)));
                return 1;
            }
            if (count == 4)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                ToLua.PushSealed(L, target.CrossFadeQueued(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (QueueMode)ToLua.CheckObject(L, 4, typeof(QueueMode))));
                return 1;
            }
            if (count == 5)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                ToLua.PushSealed(L, target.CrossFadeQueued(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (QueueMode)ToLua.CheckObject(L, 4, typeof(QueueMode)), (PlayMode)ToLua.CheckObject(L, 5, typeof(PlayMode))));
                return 1;
            }
            if (count == 3)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                ToLua.PushSealed(L, target.CrossFadeQueued(ToLua.CheckString(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.CrossFadeQueued");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EEFD40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayQueued(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                ToLua.PushSealed(L, target.PlayQueued(ToLua.CheckString(L, 2), (QueueMode)ToLua.CheckObject(L, 3, typeof(QueueMode)), (PlayMode)ToLua.CheckObject(L, 4, typeof(PlayMode))));
                return 1;
            }
            if (count == 3)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                ToLua.PushSealed(L, target.PlayQueued(ToLua.CheckString(L, 2), (QueueMode)ToLua.CheckObject(L, 3, typeof(QueueMode))));
                return 1;
            }
            if (count == 2)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                ToLua.PushSealed(L, target.PlayQueued(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.PlayQueued");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF02D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddClip(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 6)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.AddClip((AnimationClip)ToLua.CheckObject(L, 2, typeof(AnimationClip)), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), LuaDLL.luaL_checkboolean(L, 6));
                return 0;
            }
            if (count == 5)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.AddClip((AnimationClip)ToLua.CheckObject(L, 2, typeof(AnimationClip)), ToLua.CheckString(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5));
                return 0;
            }
            if (count == 3)
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.AddClip((AnimationClip)ToLua.CheckObject(L, 2, typeof(AnimationClip)), ToLua.CheckString(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.AddClip");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF08A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveClip(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<AnimationClip>(L, 2))
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.RemoveClip((AnimationClip)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
                target.RemoveClip(ToLua.ToString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animation.RemoveClip");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF0C60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetClipCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            LuaDLL.lua_pushinteger(L, target.GetClipCount());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF0E44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SyncLayer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            target.SyncLayer((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF1038
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            ToLua.Push(L, target.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF11F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetClip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animation target = (Animation)ToLua.CheckObject(L, 1, typeof(Animation));
            ToLua.PushSealed(L, target.GetClip(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF13EC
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

    // RVA: 0x1EF1630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clip(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Animation)obj).clip);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clip on a nil value"); }
    }

    // RVA: 0x1EF17CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playAutomatically(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animation)obj).playAutomatically);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playAutomatically on a nil value"); }
    }

    // RVA: 0x1EF1984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_wrapMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animation)obj).wrapMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x1EF1B34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPlaying(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animation)obj).isPlaying);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPlaying on a nil value"); }
    }

    // RVA: 0x1EF1CEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_animatePhysics(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animation)obj).animatePhysics);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index animatePhysics on a nil value"); }
    }

    // RVA: 0x1EF1EA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cullingType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animation)obj).cullingType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingType on a nil value"); }
    }

    // RVA: 0x1EF2054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localBounds(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animation)obj).localBounds);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localBounds on a nil value"); }
    }

    // RVA: 0x1EF21FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clip(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animation)obj).clip = (AnimationClip)ToLua.CheckObject(L, 2, typeof(AnimationClip));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clip on a nil value"); }
    }

    // RVA: 0x1EF23FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playAutomatically(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animation)obj).playAutomatically = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playAutomatically on a nil value"); }
    }

    // RVA: 0x1EF25B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_wrapMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animation)obj).wrapMode = (WrapMode)ToLua.CheckObject(L, 2, typeof(WrapMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index wrapMode on a nil value"); }
    }

    // RVA: 0x1EF27BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_animatePhysics(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animation)obj).animatePhysics = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index animatePhysics on a nil value"); }
    }

    // RVA: 0x1EF2974
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cullingType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animation)obj).cullingType = (AnimationCullingType)ToLua.CheckObject(L, 2, typeof(AnimationCullingType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingType on a nil value"); }
    }

    // RVA: 0x1EF2B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_localBounds(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animation)obj).localBounds = ToLua.ToBounds(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localBounds on a nil value"); }
    }

    // RVA: 0x1EF35B8
    public UnityEngine_AnimationWrap() { }
}
