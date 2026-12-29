// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  VirtualCameraFollowAndLookAtSkillWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using Cinemachine;
using LuaInterface;
using UnityEngine;

public class VirtualCameraFollowAndLookAtSkillWrap
{
    // RVA: 0x2C73180
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(VirtualCameraFollowAndLookAtSkill), typeof(MonoBehaviour), null);
        L.RegFunction("Register", _Register);
        L.RegFunction("ApplyLookAt", ApplyLookAt);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("targetType", get_targetType, set_targetType);
        L.RegVar("followName", get_followName, set_followName);
        L.RegVar("lookAtName", get_lookAtName, set_lookAtName);
        L.RegVar("VirtualCamera", get_VirtualCamera, null);
        L.EndClass();
    }

    // RVA: 0x2C71D9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _Register(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                Transform playerActorRoot =
                    (Transform)ToLua.CheckObject<Transform>(L, 1);
                VirtualCameraFollowAndLookAtSkill.Register(playerActorRoot, null);
                return 0;
            }
            if (count == 2)
            {
                Transform playerActorRoot =
                    (Transform)ToLua.CheckObject<Transform>(L, 1);
                Transform monsterActorRoot =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                VirtualCameraFollowAndLookAtSkill.Register(playerActorRoot, monsterActorRoot);
                return 0;
            }
            return LuaDLL.luaL_throw(
                L, "invalid arguments to method: VirtualCameraFollowAndLookAtSkill.Register");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2C720F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyLookAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VirtualCameraFollowAndLookAtSkill obj =
                (VirtualCameraFollowAndLookAtSkill)ToLua.CheckObject<
                    VirtualCameraFollowAndLookAtSkill>(L, 1);
            ICinemachineCamera cinemachineCamera =
                (ICinemachineCamera)ToLua.CheckObject<ICinemachineCamera>(L, 2);
            obj.ApplyLookAt(cinemachineCamera);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2C722E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2C7252C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VirtualCameraFollowAndLookAtSkill)o).targetType);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index targetType on a nil value");
        }
    }

    // RVA: 0x2C726E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_followName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((VirtualCameraFollowAndLookAtSkill)o).followName);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index followName on a nil value");
        }
    }

    // RVA: 0x2C728AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lookAtName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((VirtualCameraFollowAndLookAtSkill)o).lookAtName);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index lookAtName on a nil value");
        }
    }

    // RVA: 0x2C72A70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VirtualCamera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VirtualCameraFollowAndLookAtSkill)o).VirtualCamera);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index VirtualCamera on a nil value");
        }
    }

    // RVA: 0x2C72C1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((VirtualCameraFollowAndLookAtSkill)o).targetType =
                (VirtualCameraFollowAndLookAtSkill.TargetType)ToLua.CheckObject(
                    L, 2, typeof(VirtualCameraFollowAndLookAtSkill.TargetType));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index targetType on a nil value");
        }
    }

    // RVA: 0x2C72E38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_followName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((VirtualCameraFollowAndLookAtSkill)o).followName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index followName on a nil value");
        }
    }

    // RVA: 0x2C72FDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lookAtName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((VirtualCameraFollowAndLookAtSkill)o).lookAtName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index lookAtName on a nil value");
        }
    }

    // RVA: 0x2C734C8
    public VirtualCameraFollowAndLookAtSkillWrap()
    {
    }
}
