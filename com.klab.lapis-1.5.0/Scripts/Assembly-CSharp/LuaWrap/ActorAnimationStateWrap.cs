// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16353C8
using System;
using System.Collections.Generic;
using LuaInterface;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine;

public class ActorAnimationStateWrap
{
    // RVA: 0x16351BC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ActorAnimationState), typeof(object), null);
        L.RegFunction("SetLoopAnimation", SetLoopAnimation);
        L.RegFunction("PlayAnim", PlayAnim);
        L.RegFunction("PlayAnimRef", PlayAnimRef);
        L.RegFunction("New", _CreateActorAnimationState);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1634564
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateActorAnimationState(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: ActorAnimationState.New");
            ToLua.PushObject(L, new ActorAnimationState());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x163471C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLoopAnimation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            var animator = (Animator)ToLua.CheckObject<Animator>(L, 1);
            var controller = (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 2);
            var clip = (AnimationClip)ToLua.CheckObject(L, 3, typeof(AnimationClip));
            ToLua.Push(L, ActorAnimationState.SetLoopAnimation(animator, controller, clip));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16349A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayAnim(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var animator = (Animator)ToLua.CheckObject<Animator>(L, 1);
                var clip = (AnimationClip)ToLua.CheckObject(L, 2, typeof(AnimationClip));
                ActorAnimationState.PlayAnim(animator, clip);
                return 0;
            }
            if (count == 3)
            {
                var animator = (Animator)ToLua.CheckObject<Animator>(L, 1);
                var controller = (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 2);
                var clips = (List<AnimationClip>)ToLua.CheckObject(L, 3, typeof(List<AnimationClip>));
                ActorAnimationState.PlayAnim(animator, controller, clips);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ActorAnimationState.PlayAnim");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1634DC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayAnimRef(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var animator = (Animator)ToLua.CheckObject<Animator>(L, 1);
                var clip = (AssetRef)ToLua.CheckObject<AssetRef>(L, 2);
                ActorAnimationState.PlayAnimRef(animator, clip);
                return 0;
            }
            if (count == 3)
            {
                var animator = (Animator)ToLua.CheckObject<Animator>(L, 1);
                var controller = (AnimatorOverrideController)ToLua.CheckObject<AnimatorOverrideController>(L, 2);
                var clips = (List<AssetRef>)ToLua.CheckObject(L, 3, typeof(List<AssetRef>));
                ActorAnimationState.PlayAnimRef(animator, controller, clips);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: ActorAnimationState.PlayAnimRef");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
