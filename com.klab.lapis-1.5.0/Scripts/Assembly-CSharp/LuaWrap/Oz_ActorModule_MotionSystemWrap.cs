// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz_ActorModule_MotionSystemWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;
using Oz.GameFramework.Runtime.Resource;
using UnityEngine.Events;
using Oz.ActorModule;

public class Oz_ActorModule_MotionSystemWrap
{
    // RVA: 0x238FD28
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MotionSystem), typeof(object), null);
        L.RegFunction("LateUpdate", LateUpdate);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("SetSyncAnimaion", SetSyncAnimaion);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Resume", Resume);
        L.RegFunction("FaceAt", FaceAt);
        L.RegFunction("FaceAtImmediate", FaceAtImmediate);
        L.RegFunction("EnableAnimatorController", EnableAnimatorController);
        L.RegFunction("SetOverrideAnimatorController", SetOverrideAnimatorController);
        L.RegFunction("SetOverrideAniClip", SetOverrideAniClip);
        L.RegFunction("EnableFireEvents", EnableFireEvents);
        L.RegFunction("SwapState", SwapState);
        L.RegFunction("Play", Play);
        L.RegFunction("CrossFade", CrossFade);
        L.RegFunction("CrossFadeFixedTime", CrossFadeFixedTime);
        L.RegFunction("CrossFadeInFixedTime", CrossFadeInFixedTime);
        L.RegFunction("SetTrigger", SetTrigger);
        L.RegFunction("SetBool", SetBool);
        L.RegFunction("SetInteger", SetInteger);
        L.RegFunction("IsState", IsState);
        L.RegFunction("IsInTransition", IsInTransition);
        L.RegFunction("GetCurAniLength", GetCurAniLength);
        L.RegFunction("GetAnimLength", GetAnimLength);
        L.RegFunction("GetAllStateName", GetAllStateName);
        L.RegFunction("Update", Update);
        L.RegFunction("New", _CreateOz_ActorModule_MotionSystem);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("HeadDirection", get_HeadDirection, null);
        L.RegVar("IKTimelineController", get_IKTimelineController, null);
        L.EndClass();
    }

    // RVA: 0x238B5CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_MotionSystem(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 2)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to ctor method: Oz.ActorModule.MotionSystem.New");
            }
            ModelSystem modelSystem =
                (ModelSystem)ToLua.CheckObject<ModelSystem>(L, 1);
            MotionController motionController =
                (MotionController)ToLua.CheckObject<MotionController>(L, 2);
            MotionSystem obj = new MotionSystem(modelSystem, motionController);
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238B85C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LateUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            obj.LateUpdate();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238B9E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238BB6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            obj.Destroy();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238BCF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSyncAnimaion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            AnimationSyncSource sync =
                (AnimationSyncSource)ToLua.CheckObject<AnimationSyncSource>(L, 2);
            obj.SetSyncAnimaion(sync);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238BEDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            obj.Pause();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238C064
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Resume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            obj.Resume();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238C1EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FaceAt(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                obj.FaceAt(target, 1f);
                return 0;
            }
            if (top == 3)
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                float weight = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.FaceAt(target, weight);
                return 0;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.ActorModule.MotionSystem.FaceAt");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238C588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FaceAtImmediate(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                obj.FaceAtImmediate(target, 1f);
                return 0;
            }
            if (top == 3)
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                float weight = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.FaceAtImmediate(target, weight);
                return 0;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.ActorModule.MotionSystem.FaceAtImmediate");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238C924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnableAnimatorController(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            bool enabled = LuaDLL.luaL_checkboolean(L, 2);
            obj.EnableAnimatorController(enabled);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238CAF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOverrideAnimatorController(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                if (TypeChecker.CheckTypes<RuntimeAnimatorController>(L, 2))
                {
                    MotionSystem obj =
                        (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                    RuntimeAnimatorController controller =
                        (RuntimeAnimatorController)ToLua.ToObject(L, 2);
                    obj.SetOverrideAnimatorController(controller);
                    return 0;
                }
                if (TypeChecker.CheckTypes<AssetRef>(L, 2))
                {
                    MotionSystem obj =
                        (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                    AssetRef controller =
                        (AssetRef)ToLua.ToObject(L, 2);
                    obj.SetOverrideAnimatorController(controller);
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.ActorModule.MotionSystem.SetOverrideAnimatorController");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238CECC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetOverrideAniClip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            string clipName = ToLua.CheckString(L, 2);
            string newClipName = ToLua.CheckString(L, 3);
            obj.SetOverrideAniClip(clipName, newClipName);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238D098
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int EnableFireEvents(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            bool enabled = LuaDLL.luaL_checkboolean(L, 2);
            obj.EnableFireEvents(enabled);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238D26C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SwapState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            string ret = obj.SwapState();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238D430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 3)
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                string stateName = ToLua.CheckString(L, 2);
                float normalizedTime = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.Play(stateName, normalizedTime);
                return 0;
            }
            if (top == 2)
            {
                if (TypeChecker.CheckTypes<AssetRef>(L, 2))
                {
                    MotionSystem obj =
                        (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                    AssetRef clip = (AssetRef)ToLua.ToObject(L, 2);
                    obj.Play(clip);
                    return 0;
                }
                if (TypeChecker.CheckTypes<AnimationClip>(L, 2))
                {
                    MotionSystem obj =
                        (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                    AnimationClip clip = (AnimationClip)ToLua.ToObject(L, 2);
                    obj.Play(clip);
                    return 0;
                }
                if (TypeChecker.CheckTypes<string>(L, 2))
                {
                    MotionSystem obj =
                        (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                    string stateName = ToLua.ToString(L, 2);
                    obj.Play(stateName);
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.ActorModule.MotionSystem.Play");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238D9C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFade(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top != 3)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to method: Oz.ActorModule.MotionSystem.CrossFade");
            }
            if (TypeChecker.CheckTypes<AssetRef, float>(L, 2))
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                AssetRef clip = (AssetRef)ToLua.ToObject(L, 2);
                float duration = (float)LuaDLL.lua_tonumber(L, 3);
                obj.CrossFade(clip, duration);
                return 0;
            }
            if (TypeChecker.CheckTypes<AnimationClip, float>(L, 2))
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                AnimationClip clip = (AnimationClip)ToLua.ToObject(L, 2);
                float duration = (float)LuaDLL.lua_tonumber(L, 3);
                obj.CrossFade(clip, duration);
                return 0;
            }
            if (TypeChecker.CheckTypes<string, float>(L, 2))
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                string stateName = ToLua.ToString(L, 2);
                float duration = (float)LuaDLL.lua_tonumber(L, 3);
                obj.CrossFade(stateName, duration);
                return 0;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.ActorModule.MotionSystem.CrossFade");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238DF08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeFixedTime(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top != 3)
            {
                return LuaDLL.luaL_throw(L,
                    "invalid arguments to method: Oz.ActorModule.MotionSystem.CrossFadeFixedTime");
            }
            if (TypeChecker.CheckTypes<AssetRef, float>(L, 2))
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                AssetRef clip = (AssetRef)ToLua.ToObject(L, 2);
                float duration = (float)LuaDLL.lua_tonumber(L, 3);
                obj.CrossFadeFixedTime(clip, duration);
                return 0;
            }
            if (TypeChecker.CheckTypes<AnimationClip, float>(L, 2))
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                AnimationClip clip = (AnimationClip)ToLua.ToObject(L, 2);
                float duration = (float)LuaDLL.lua_tonumber(L, 3);
                obj.CrossFadeFixedTime(clip, duration);
                return 0;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.ActorModule.MotionSystem.CrossFadeFixedTime");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238E320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeInFixedTime(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 3)
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                string stateName = ToLua.CheckString(L, 2);
                float duration = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.CrossFadeInFixedTime(stateName, duration, "Body");
                return 0;
            }
            if (top == 4)
            {
                if (TypeChecker.CheckTypes<string>(L, 4))
                {
                    MotionSystem obj =
                        (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                    string stateName = ToLua.CheckString(L, 2);
                    float duration = (float)LuaDLL.luaL_checknumber(L, 3);
                    string layerName = ToLua.ToString(L, 4);
                    obj.CrossFadeInFixedTime(stateName, duration, layerName);
                    return 0;
                }
                if (TypeChecker.CheckTypes<UnityAction>(L, 4))
                {
                    MotionSystem obj =
                        (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                    string stateName = ToLua.CheckString(L, 2);
                    float duration = (float)LuaDLL.luaL_checknumber(L, 3);
                    UnityAction onCrossFadeComp =
                        (UnityAction)ToLua.ToObject(L, 4);
                    obj.CrossFadeInFixedTime(stateName, duration, onCrossFadeComp);
                    return 0;
                }
            }
            if (top == 5)
            {
                MotionSystem obj =
                    (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
                string stateName = ToLua.CheckString(L, 2);
                float duration = (float)LuaDLL.luaL_checknumber(L, 3);
                UnityAction onCrossFadeComp =
                    (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 4);
                string layerName = ToLua.CheckString(L, 5);
                obj.CrossFadeInFixedTime(
                    stateName, duration, onCrossFadeComp, layerName);
                return 0;
            }
            return LuaDLL.luaL_throw(L,
                "invalid arguments to method: Oz.ActorModule.MotionSystem.CrossFadeInFixedTime");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238E9AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTrigger(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            string name = ToLua.CheckString(L, 2);
            obj.SetTrigger(name);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238EB60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBool(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            string name = ToLua.CheckString(L, 2);
            bool value = LuaDLL.luaL_checkboolean(L, 3);
            obj.SetBool(name, value);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238ED50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInteger(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            string name = ToLua.CheckString(L, 2);
            int value = (int)LuaDLL.luaL_checknumber(L, 3);
            obj.SetInteger(name, value);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238EF40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            string name = ToLua.CheckString(L, 2);
            bool ret = obj.IsState(name);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238F130
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsInTransition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            bool ret = obj.IsInTransition();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238F2F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurAniLength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            float ret = obj.GetCurAniLength();
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238F4C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAnimLength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            string name = ToLua.CheckString(L, 2);
            float ret = obj.GetAnimLength(name);
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238F6C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAllStateName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            LuaTable ret = obj.GetAllStateName();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238F860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Update(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MotionSystem obj =
                (MotionSystem)ToLua.CheckObject<MotionSystem>(L, 1);
            obj.Update();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x238F9E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HeadDirection(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((MotionSystem)o).HeadDirection);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index HeadDirection on a nil value");
        }
    }

    // RVA: 0x238FB88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IKTimelineController(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((MotionSystem)o).IKTimelineController);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index IKTimelineController on a nil value");
        }
    }

    // RVA: 0x239057C
    public Oz_ActorModule_MotionSystemWrap()
    {
    }
}
