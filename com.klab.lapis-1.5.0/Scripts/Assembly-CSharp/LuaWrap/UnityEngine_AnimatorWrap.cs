using System;
using LuaInterface;
using UnityEngine;
using System.Collections.Generic;

public class UnityEngine_AnimatorWrap
{
    // RVA: 0x1F09890
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Animator), typeof(Behaviour), null);
        L.RegFunction("GetFloat", GetFloat);
        L.RegFunction("SetFloat", SetFloat);
        L.RegFunction("GetBool", GetBool);
        L.RegFunction("SetBool", SetBool);
        L.RegFunction("GetInteger", GetInteger);
        L.RegFunction("SetInteger", SetInteger);
        L.RegFunction("SetTrigger", SetTrigger);
        L.RegFunction("ResetTrigger", ResetTrigger);
        L.RegFunction("IsParameterControlledByCurve", IsParameterControlledByCurve);
        L.RegFunction("GetIKPosition", GetIKPosition);
        L.RegFunction("SetIKPosition", SetIKPosition);
        L.RegFunction("GetIKRotation", GetIKRotation);
        L.RegFunction("SetIKRotation", SetIKRotation);
        L.RegFunction("GetIKPositionWeight", GetIKPositionWeight);
        L.RegFunction("SetIKPositionWeight", SetIKPositionWeight);
        L.RegFunction("GetIKRotationWeight", GetIKRotationWeight);
        L.RegFunction("SetIKRotationWeight", SetIKRotationWeight);
        L.RegFunction("GetIKHintPosition", GetIKHintPosition);
        L.RegFunction("SetIKHintPosition", SetIKHintPosition);
        L.RegFunction("GetIKHintPositionWeight", GetIKHintPositionWeight);
        L.RegFunction("SetIKHintPositionWeight", SetIKHintPositionWeight);
        L.RegFunction("SetLookAtPosition", SetLookAtPosition);
        L.RegFunction("SetLookAtWeight", SetLookAtWeight);
        L.RegFunction("SetBoneLocalRotation", SetBoneLocalRotation);
        L.RegFunction("GetBehaviours", GetBehaviours);
        L.RegFunction("GetLayerName", GetLayerName);
        L.RegFunction("GetLayerIndex", GetLayerIndex);
        L.RegFunction("GetLayerWeight", GetLayerWeight);
        L.RegFunction("SetLayerWeight", SetLayerWeight);
        L.RegFunction("GetCurrentAnimatorStateInfo", GetCurrentAnimatorStateInfo);
        L.RegFunction("GetNextAnimatorStateInfo", GetNextAnimatorStateInfo);
        L.RegFunction("GetAnimatorTransitionInfo", GetAnimatorTransitionInfo);
        L.RegFunction("GetCurrentAnimatorClipInfoCount", GetCurrentAnimatorClipInfoCount);
        L.RegFunction("GetNextAnimatorClipInfoCount", GetNextAnimatorClipInfoCount);
        L.RegFunction("GetCurrentAnimatorClipInfo", GetCurrentAnimatorClipInfo);
        L.RegFunction("GetNextAnimatorClipInfo", GetNextAnimatorClipInfo);
        L.RegFunction("IsInTransition", IsInTransition);
        L.RegFunction("GetParameter", GetParameter);
        L.RegFunction("MatchTarget", MatchTarget);
        L.RegFunction("InterruptMatchTarget", InterruptMatchTarget);
        L.RegFunction("CrossFadeInFixedTime", CrossFadeInFixedTime);
        L.RegFunction("WriteDefaultValues", WriteDefaultValues);
        L.RegFunction("CrossFade", CrossFade);
        L.RegFunction("PlayInFixedTime", PlayInFixedTime);
        L.RegFunction("Play", Play);
        L.RegFunction("SetTarget", SetTarget);
        L.RegFunction("GetBoneTransform", GetBoneTransform);
        L.RegFunction("StartPlayback", StartPlayback);
        L.RegFunction("StopPlayback", StopPlayback);
        L.RegFunction("StartRecording", StartRecording);
        L.RegFunction("StopRecording", StopRecording);
        L.RegFunction("HasState", HasState);
        L.RegFunction("StringToHash", StringToHash);
        L.RegFunction("Update", Update);
        L.RegFunction("Rebind", Rebind);
        L.RegFunction("ApplyBuiltinRootMotion", ApplyBuiltinRootMotion);
        L.RegFunction("New", _CreateUnityEngine_Animator);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("isOptimizable", get_isOptimizable, null);
        L.RegVar("isHuman", get_isHuman, null);
        L.RegVar("hasRootMotion", get_hasRootMotion, null);
        L.RegVar("humanScale", get_humanScale, null);
        L.RegVar("isInitialized", get_isInitialized, null);
        L.RegVar("deltaPosition", get_deltaPosition, null);
        L.RegVar("deltaRotation", get_deltaRotation, null);
        L.RegVar("velocity", get_velocity, null);
        L.RegVar("angularVelocity", get_angularVelocity, null);
        L.RegVar("rootPosition", get_rootPosition, set_rootPosition);
        L.RegVar("rootRotation", get_rootRotation, set_rootRotation);
        L.RegVar("applyRootMotion", get_applyRootMotion, set_applyRootMotion);
        L.RegVar("updateMode", get_updateMode, set_updateMode);
        L.RegVar("hasTransformHierarchy", get_hasTransformHierarchy, null);
        L.RegVar("gravityWeight", get_gravityWeight, null);
        L.RegVar("bodyPosition", get_bodyPosition, set_bodyPosition);
        L.RegVar("bodyRotation", get_bodyRotation, set_bodyRotation);
        L.RegVar("stabilizeFeet", get_stabilizeFeet, set_stabilizeFeet);
        L.RegVar("layerCount", get_layerCount, null);
        L.RegVar("parameters", get_parameters, null);
        L.RegVar("parameterCount", get_parameterCount, null);
        L.RegVar("feetPivotActive", get_feetPivotActive, set_feetPivotActive);
        L.RegVar("pivotWeight", get_pivotWeight, null);
        L.RegVar("pivotPosition", get_pivotPosition, null);
        L.RegVar("isMatchingTarget", get_isMatchingTarget, null);
        L.RegVar("speed", get_speed, set_speed);
        L.RegVar("targetPosition", get_targetPosition, null);
        L.RegVar("targetRotation", get_targetRotation, null);
        L.RegVar("cullingMode", get_cullingMode, set_cullingMode);
        L.RegVar("playbackTime", get_playbackTime, set_playbackTime);
        L.RegVar("recorderStartTime", get_recorderStartTime, set_recorderStartTime);
        L.RegVar("recorderStopTime", get_recorderStopTime, set_recorderStopTime);
        L.RegVar("recorderMode", get_recorderMode, null);
        L.RegVar("runtimeAnimatorController", get_runtimeAnimatorController, set_runtimeAnimatorController);
        L.RegVar("hasBoundPlayables", get_hasBoundPlayables, null);
        L.RegVar("avatar", get_avatar, set_avatar);
        L.RegVar("playableGraph", get_playableGraph, null);
        L.RegVar("layersAffectMassCenter", get_layersAffectMassCenter, set_layersAffectMassCenter);
        L.RegVar("leftFeetBottomHeight", get_leftFeetBottomHeight, null);
        L.RegVar("rightFeetBottomHeight", get_rightFeetBottomHeight, null);
        L.RegVar("logWarnings", get_logWarnings, set_logWarnings);
        L.RegVar("fireEvents", get_fireEvents, set_fireEvents);
        L.RegVar("keepAnimatorControllerStateOnDisable", get_keepAnimatorControllerStateOnDisable, set_keepAnimatorControllerStateOnDisable);
        L.EndClass();
    }

    // RVA: 0x1EF70F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Animator(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Animator.New");
            ToLua.Push(L, new Animator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF72B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetFloat(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushnumber(L, target.GetFloat((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushnumber(L, target.GetFloat(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.GetFloat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF7674
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFloat(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5 && TypeChecker.CheckTypes<int, float, float, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetFloat((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetFloat((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<string, float, float, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetFloat(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetFloat(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.SetFloat");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF7D18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushboolean(L, target.GetBool((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushboolean(L, target.GetBool(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.GetBool");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF80D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBool(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, bool>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetBool((int)LuaDLL.lua_tonumber(L, 2), LuaDLL.lua_toboolean(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, bool>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetBool(ToLua.ToString(L, 2), LuaDLL.lua_toboolean(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.SetBool");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF8490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetInteger(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushinteger(L, target.GetInteger((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushinteger(L, target.GetInteger(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.GetInteger");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF8848
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetInteger(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetInteger((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetInteger(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.SetInteger");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF8C08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTrigger(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetTrigger((int)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetTrigger(ToLua.ToString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.SetTrigger");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF8F74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetTrigger(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.ResetTrigger((int)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.ResetTrigger(ToLua.ToString(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.ResetTrigger");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF92E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsParameterControlledByCurve(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushboolean(L, target.IsParameterControlledByCurve((int)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                LuaDLL.lua_pushboolean(L, target.IsParameterControlledByCurve(ToLua.ToString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.IsParameterControlledByCurve");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF9698
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIKPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.Push(L, target.GetIKPosition((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF98D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetIKPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetIKPosition((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal)), ToLua.ToVector3(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF9B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIKRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.Push(L, target.GetIKRotation((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF9D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetIKRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetIKRotation((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal)), ToLua.ToQuaternion(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EF9F80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIKPositionWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushnumber(L, target.GetIKPositionWeight((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFA1EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetIKPositionWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetIKPositionWeight((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal)), (float)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFA454
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIKRotationWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushnumber(L, target.GetIKRotationWeight((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFA6C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetIKRotationWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetIKRotationWeight((AvatarIKGoal)ToLua.CheckObject(L, 2, typeof(AvatarIKGoal)), (float)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFA928
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIKHintPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.Push(L, target.GetIKHintPosition((AvatarIKHint)ToLua.CheckObject(L, 2, typeof(AvatarIKHint))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFAB60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetIKHintPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetIKHintPosition((AvatarIKHint)ToLua.CheckObject(L, 2, typeof(AvatarIKHint)), ToLua.ToVector3(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFAD9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIKHintPositionWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushnumber(L, target.GetIKHintPositionWeight((AvatarIKHint)ToLua.CheckObject(L, 2, typeof(AvatarIKHint))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFB008
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetIKHintPositionWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetIKHintPositionWeight((AvatarIKHint)ToLua.CheckObject(L, 2, typeof(AvatarIKHint)), (float)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFB270
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLookAtPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetLookAtPosition(ToLua.ToVector3(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFB41C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLookAtWeight(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetLookAtWeight((float)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            if (count == 6)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetLookAtWeight((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6));
                return 0;
            }
            if (count == 4)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetLookAtWeight((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 5)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetLookAtWeight((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5));
                return 0;
            }
            if (count == 3)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.SetLookAtWeight((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.SetLookAtWeight");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFBAE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBoneLocalRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetBoneLocalRotation((HumanBodyBones)ToLua.CheckObject(L, 2, typeof(HumanBodyBones)), ToLua.ToQuaternion(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFBD24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBehaviours(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.Push(L, target.GetBehaviours((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFBF38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLayerName(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushstring(L, target.GetLayerName((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFC124
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLayerIndex(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushinteger(L, target.GetLayerIndex(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFC314
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLayerWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushnumber(L, target.GetLayerWeight((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFC500
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLayerWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetLayerWeight((int)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFC6FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurrentAnimatorStateInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.PushValue(L, target.GetCurrentAnimatorStateInfo((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFC908
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNextAnimatorStateInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.PushValue(L, target.GetNextAnimatorStateInfo((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFCB14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAnimatorTransitionInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.PushValue(L, target.GetAnimatorTransitionInfo((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFCD14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurrentAnimatorClipInfoCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushinteger(L, target.GetCurrentAnimatorClipInfoCount((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFCF00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNextAnimatorClipInfoCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushinteger(L, target.GetNextAnimatorClipInfoCount((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFD0EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCurrentAnimatorClipInfo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.GetCurrentAnimatorClipInfo((int)LuaDLL.luaL_checknumber(L, 2), (List<AnimatorClipInfo>)ToLua.CheckObject(L, 3, typeof(List<AnimatorClipInfo>)));
                return 0;
            }
            if (count == 2)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                ToLua.Push(L, target.GetCurrentAnimatorClipInfo((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.GetCurrentAnimatorClipInfo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFD4B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNextAnimatorClipInfo(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.GetNextAnimatorClipInfo((int)LuaDLL.luaL_checknumber(L, 2), (List<AnimatorClipInfo>)ToLua.CheckObject(L, 3, typeof(List<AnimatorClipInfo>)));
                return 0;
            }
            if (count == 2)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                ToLua.Push(L, target.GetNextAnimatorClipInfo((int)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.GetNextAnimatorClipInfo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFD884
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsInTransition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushboolean(L, target.IsInTransition((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFDA70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetParameter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.PushObject(L, target.GetParameter((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFDC5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MatchTarget(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 8)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.MatchTarget(ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (AvatarTarget)ToLua.CheckObject(L, 4, typeof(AvatarTarget)), StackTraits<MatchTargetWeightMask>.Check(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (float)LuaDLL.luaL_checknumber(L, 7), LuaDLL.luaL_checkboolean(L, 8));
                return 0;
            }
            if (count == 7)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.MatchTarget(ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (AvatarTarget)ToLua.CheckObject(L, 4, typeof(AvatarTarget)), StackTraits<MatchTargetWeightMask>.Check(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (float)LuaDLL.luaL_checknumber(L, 7));
                return 0;
            }
            if (count == 6)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.MatchTarget(ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (AvatarTarget)ToLua.CheckObject(L, 4, typeof(AvatarTarget)), StackTraits<MatchTargetWeightMask>.Check(L, 5), (float)LuaDLL.luaL_checknumber(L, 6));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.MatchTarget");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFE52C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InterruptMatchTarget(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.InterruptMatchTarget(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.InterruptMatchTarget();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.InterruptMatchTarget");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFE7F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFadeInFixedTime(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<int, float, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 6 && TypeChecker.CheckTypes<int, float, int, float, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<int, float, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<string, float, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 6 && TypeChecker.CheckTypes<string, float, int, float, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, float, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFadeInFixedTime(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.CrossFadeInFixedTime");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFF448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WriteDefaultValues(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.WriteDefaultValues();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1EFF5D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFade(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<int, float, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 6 && TypeChecker.CheckTypes<int, float, int, float, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<int, float, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade((int)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<string, float, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5));
                return 0;
            }
            if (count == 6 && TypeChecker.CheckTypes<string, float, int, float, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (float)LuaDLL.lua_tonumber(L, 6));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, float, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.CrossFade(ToLua.ToString(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.CrossFade");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F00224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayInFixedTime(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<int, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.PlayInFixedTime((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.PlayInFixedTime((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.PlayInFixedTime((int)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.PlayInFixedTime(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.PlayInFixedTime(ToLua.ToString(L, 2));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.PlayInFixedTime(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.PlayInFixedTime");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F00A8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<int, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.Play((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<int, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.Play((int)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.Play((int)LuaDLL.lua_tonumber(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<string, int>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.Play(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.Play(ToLua.ToString(L, 2));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<string, int, float>(L, 2))
            {
                Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
                target.Play(ToLua.ToString(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Animator.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F012F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.SetTarget((AvatarTarget)ToLua.CheckObject(L, 2, typeof(AvatarTarget)), (float)LuaDLL.luaL_checknumber(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F0155C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBoneTransform(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            ToLua.Push(L, target.GetBoneTransform((HumanBodyBones)ToLua.CheckObject(L, 2, typeof(HumanBodyBones))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F01798
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartPlayback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.StartPlayback();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F01920
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopPlayback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.StopPlayback();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F01AA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StartRecording(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.StartRecording((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F01C7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopRecording(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.StopRecording();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F01E04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            LuaDLL.lua_pushboolean(L, target.HasState((int)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F02018
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StringToHash(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, Animator.StringToHash(ToLua.CheckString(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F02194
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Update(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.Update((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F02368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.Rebind();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F024F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyBuiltinRootMotion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Animator target = (Animator)ToLua.CheckObject<Animator>(L, 1);
            target.ApplyBuiltinRootMotion();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F02678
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

    // RVA: 0x1F028BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isOptimizable(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).isOptimizable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isOptimizable on a nil value"); }
    }

    // RVA: 0x1F02A90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isHuman(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).isHuman);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isHuman on a nil value"); }
    }

    // RVA: 0x1F02C64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasRootMotion(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).hasRootMotion);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hasRootMotion on a nil value"); }
    }

    // RVA: 0x1F02E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_humanScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).humanScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index humanScale on a nil value"); }
    }

    // RVA: 0x1F03018
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isInitialized(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).isInitialized);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isInitialized on a nil value"); }
    }

    // RVA: 0x1F031EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deltaPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).deltaPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index deltaPosition on a nil value"); }
    }

    // RVA: 0x1F03398
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deltaRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).deltaRotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index deltaRotation on a nil value"); }
    }

    // RVA: 0x1F03544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).velocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x1F036F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_angularVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).angularVelocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index angularVelocity on a nil value"); }
    }

    // RVA: 0x1F0389C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rootPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).rootPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rootPosition on a nil value"); }
    }

    // RVA: 0x1F03A48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rootRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).rootRotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rootRotation on a nil value"); }
    }

    // RVA: 0x1F03BF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_applyRootMotion(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).applyRootMotion);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index applyRootMotion on a nil value"); }
    }

    // RVA: 0x1F03DC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_updateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).updateMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index updateMode on a nil value"); }
    }

    // RVA: 0x1F03F94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasTransformHierarchy(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).hasTransformHierarchy);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hasTransformHierarchy on a nil value"); }
    }

    // RVA: 0x1F04168
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gravityWeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).gravityWeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index gravityWeight on a nil value"); }
    }

    // RVA: 0x1F04348
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bodyPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).bodyPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bodyPosition on a nil value"); }
    }

    // RVA: 0x1F044F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bodyRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).bodyRotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bodyRotation on a nil value"); }
    }

    // RVA: 0x1F046A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stabilizeFeet(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).stabilizeFeet);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stabilizeFeet on a nil value"); }
    }

    // RVA: 0x1F04874
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layerCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Animator)obj).layerCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layerCount on a nil value"); }
    }

    // RVA: 0x1F04A48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_parameters(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).parameters);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index parameters on a nil value"); }
    }

    // RVA: 0x1F04BF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_parameterCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Animator)obj).parameterCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index parameterCount on a nil value"); }
    }

    // RVA: 0x1F04DCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_feetPivotActive(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).feetPivotActive);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index feetPivotActive on a nil value"); }
    }

    // RVA: 0x1F04FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pivotWeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).pivotWeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pivotWeight on a nil value"); }
    }

    // RVA: 0x1F0518C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pivotPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).pivotPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pivotPosition on a nil value"); }
    }

    // RVA: 0x1F05338
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isMatchingTarget(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).isMatchingTarget);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isMatchingTarget on a nil value"); }
    }

    // RVA: 0x1F0550C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_speed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).speed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index speed on a nil value"); }
    }

    // RVA: 0x1F056EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).targetPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetPosition on a nil value"); }
    }

    // RVA: 0x1F05898
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).targetRotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetRotation on a nil value"); }
    }

    // RVA: 0x1F05A44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cullingMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).cullingMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMode on a nil value"); }
    }

    // RVA: 0x1F05C10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playbackTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).playbackTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playbackTime on a nil value"); }
    }

    // RVA: 0x1F05DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_recorderStartTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).recorderStartTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index recorderStartTime on a nil value"); }
    }

    // RVA: 0x1F05FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_recorderStopTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).recorderStopTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index recorderStopTime on a nil value"); }
    }

    // RVA: 0x1F061B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_recorderMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).recorderMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index recorderMode on a nil value"); }
    }

    // RVA: 0x1F0637C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_runtimeAnimatorController(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).runtimeAnimatorController);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index runtimeAnimatorController on a nil value"); }
    }

    // RVA: 0x1F0652C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasBoundPlayables(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).hasBoundPlayables);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hasBoundPlayables on a nil value"); }
    }

    // RVA: 0x1F06700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_avatar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Animator)obj).avatar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index avatar on a nil value"); }
    }

    // RVA: 0x1F068B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_playableGraph(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Animator)obj).playableGraph);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playableGraph on a nil value"); }
    }

    // RVA: 0x1F06A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layersAffectMassCenter(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).layersAffectMassCenter);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layersAffectMassCenter on a nil value"); }
    }

    // RVA: 0x1F06C48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_leftFeetBottomHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).leftFeetBottomHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index leftFeetBottomHeight on a nil value"); }
    }

    // RVA: 0x1F06E28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rightFeetBottomHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Animator)obj).rightFeetBottomHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rightFeetBottomHeight on a nil value"); }
    }

    // RVA: 0x1F07008
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_logWarnings(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).logWarnings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index logWarnings on a nil value"); }
    }

    // RVA: 0x1F071DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fireEvents(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).fireEvents);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fireEvents on a nil value"); }
    }

    // RVA: 0x1F073B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_keepAnimatorControllerStateOnDisable(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Animator)obj).keepAnimatorControllerStateOnDisable);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index keepAnimatorControllerStateOnDisable on a nil value"); }
    }

    // RVA: 0x1F07584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rootPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).rootPosition = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rootPosition on a nil value"); }
    }

    // RVA: 0x1F07730
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rootRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).rootRotation = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rootRotation on a nil value"); }
    }

    // RVA: 0x1F078DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_applyRootMotion(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).applyRootMotion = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index applyRootMotion on a nil value"); }
    }

    // RVA: 0x1F07AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_updateMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).updateMode = (AnimatorUpdateMode)ToLua.CheckObject(L, 2, typeof(AnimatorUpdateMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index updateMode on a nil value"); }
    }

    // RVA: 0x1F07CD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bodyPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).bodyPosition = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bodyPosition on a nil value"); }
    }

    // RVA: 0x1F07E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bodyRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).bodyRotation = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index bodyRotation on a nil value"); }
    }

    // RVA: 0x1F0802C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stabilizeFeet(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).stabilizeFeet = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stabilizeFeet on a nil value"); }
    }

    // RVA: 0x1F08200
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_feetPivotActive(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).feetPivotActive = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index feetPivotActive on a nil value"); }
    }

    // RVA: 0x1F083D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_speed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).speed = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index speed on a nil value"); }
    }

    // RVA: 0x1F085A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cullingMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).cullingMode = (AnimatorCullingMode)ToLua.CheckObject(L, 2, typeof(AnimatorCullingMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMode on a nil value"); }
    }

    // RVA: 0x1F087CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_playbackTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).playbackTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index playbackTime on a nil value"); }
    }

    // RVA: 0x1F089A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_recorderStartTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).recorderStartTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index recorderStartTime on a nil value"); }
    }

    // RVA: 0x1F08B74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_recorderStopTime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).recorderStopTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index recorderStopTime on a nil value"); }
    }

    // RVA: 0x1F08D48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_runtimeAnimatorController(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).runtimeAnimatorController = (RuntimeAnimatorController)ToLua.CheckObject<RuntimeAnimatorController>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index runtimeAnimatorController on a nil value"); }
    }

    // RVA: 0x1F08F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_avatar(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).avatar = (Avatar)ToLua.CheckObject<Avatar>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index avatar on a nil value"); }
    }

    // RVA: 0x1F09140
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_layersAffectMassCenter(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).layersAffectMassCenter = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layersAffectMassCenter on a nil value"); }
    }

    // RVA: 0x1F09314
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_logWarnings(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).logWarnings = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index logWarnings on a nil value"); }
    }

    // RVA: 0x1F094E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fireEvents(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).fireEvents = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fireEvents on a nil value"); }
    }

    // RVA: 0x1F096BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_keepAnimatorControllerStateOnDisable(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Animator)obj).keepAnimatorControllerStateOnDisable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index keepAnimatorControllerStateOnDisable on a nil value"); }
    }

    // RVA: 0x1F0B634
    public UnityEngine_AnimatorWrap() { }
}
