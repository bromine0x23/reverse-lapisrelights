// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20B2760
using System;
using LuaInterface;
using Oz.Utility;
using UnityEngine;

public class Oz_Utility_CinemachineUtilWrap
{
    // RVA: 0x20B2328
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("CinemachineUtil");
        L.RegFunction("SetFollowTarget", SetFollowTarget);
        L.RegFunction("SetLookAtTarget", SetLookAtTarget);
        L.RegFunction("SetDollyCameraPathPosition", SetDollyCameraPathPosition);
        L.RegFunction("MoveDollyCamera", MoveDollyCamera);
        L.RegFunction("SetScreenX", SetScreenX);
        L.RegFunction("SetScreenY", SetScreenY);
        L.RegFunction("SetFieldOfView", SetFieldOfView);
        L.RegFunction("SetDeadZoneWidth", SetDeadZoneWidth);
        L.RegFunction("SetDeadZoneHeight", SetDeadZoneHeight);
        L.RegFunction("SetPriority", SetPriority);
        L.RegFunction("ResetTargetGroup", ResetTargetGroup);
        L.RegFunction("SetTargetGroup", SetTargetGroup);
        L.RegFunction("AddTargetGroupMember", AddTargetGroupMember);
        L.RegFunction("RemoveTargetGroupMember", RemoveTargetGroupMember);
        L.RegFunction("ActiveCameraCullingMask", ActiveCameraCullingMask);
        L.EndStaticLibs();
    }

    // RVA: 0x20B0228
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFollowTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            CinemachineUtil.SetFollowTarget(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B0424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLookAtTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            CinemachineUtil.SetLookAtTarget(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B0620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDollyCameraPathPosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.SetDollyCameraPathPosition(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B0810
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MoveDollyCamera(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.MoveDollyCamera(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B0A00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScreenX(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.SetScreenX(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B0BF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetScreenY(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.SetScreenY(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B0DE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetFieldOfView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.SetFieldOfView(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B0FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDeadZoneWidth(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.SetDeadZoneWidth(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B11C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDeadZoneHeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.SetDeadZoneHeight(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B13B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPriority(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            CinemachineUtil.SetPriority(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B15A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetTargetGroup(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            CinemachineUtil.ResetTargetGroup(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B1744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTargetGroup(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
            Transform arg2 = (Transform)ToLua.CheckObject<Transform>(L, 3);
            CinemachineUtil.SetTargetGroup(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B19A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddTargetGroupMember(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                CinemachineUtil.AddTargetGroupMember(arg0, arg1);
                return 0;
            }
            else if (count == 3)
            {
                GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 3);
                CinemachineUtil.AddTargetGroupMember(arg0, arg1, arg2);
                return 0;
            }
            else if (count == 4)
            {
                GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
                Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 3);
                float arg3 = (float)LuaDLL.luaL_checknumber(L, 4);
                CinemachineUtil.AddTargetGroupMember(arg0, arg1, arg2, arg3);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.Utility.CinemachineUtil.AddTargetGroupMember");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B1F04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveTargetGroupMember(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            Transform arg1 = (Transform)ToLua.CheckObject<Transform>(L, 2);
            CinemachineUtil.RemoveTargetGroupMember(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20B211C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ActiveCameraCullingMask(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject));
            bool arg1 = LuaDLL.luaL_checkboolean(L, 2);
            int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
            CinemachineUtil.ActiveCameraCullingMask(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
