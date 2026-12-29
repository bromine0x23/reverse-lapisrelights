using System;
using LuaInterface;
using UnityEngine;
using Cinemachine;

public class Cinemachine_CinemachineBrainWrap
{
    // RVA: 0x20F64B0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CinemachineBrain), typeof(MonoBehaviour), null);
        L.RegFunction("GetSoloGUIColor", GetSoloGUIColor);
        L.RegFunction("ManualUpdate", ManualUpdate);
        L.RegFunction("SetCameraOverride", SetCameraOverride);
        L.RegFunction("ReleaseCameraOverride", ReleaseCameraOverride);
        L.RegFunction("ComputeCurrentBlend", ComputeCurrentBlend);
        L.RegFunction("IsLive", IsLive);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_ShowDebugText", get_m_ShowDebugText, set_m_ShowDebugText);
        L.RegVar("m_ShowCameraFrustum", get_m_ShowCameraFrustum, set_m_ShowCameraFrustum);
        L.RegVar("m_IgnoreTimeScale", get_m_IgnoreTimeScale, set_m_IgnoreTimeScale);
        L.RegVar("m_WorldUpOverride", get_m_WorldUpOverride, set_m_WorldUpOverride);
        L.RegVar("m_UpdateMethod", get_m_UpdateMethod, set_m_UpdateMethod);
        L.RegVar("m_BlendUpdateMethod", get_m_BlendUpdateMethod, set_m_BlendUpdateMethod);
        L.RegVar("m_DefaultBlend", get_m_DefaultBlend, set_m_DefaultBlend);
        L.RegVar("m_CustomBlends", get_m_CustomBlends, set_m_CustomBlends);
        L.RegVar("m_CameraCutEvent", get_m_CameraCutEvent, set_m_CameraCutEvent);
        L.RegVar("m_CameraActivatedEvent", get_m_CameraActivatedEvent, set_m_CameraActivatedEvent);
        L.RegVar("OutputCamera", get_OutputCamera, null);
        L.RegVar("SoloCamera", get_SoloCamera, set_SoloCamera);
        L.RegVar("DefaultWorldUp", get_DefaultWorldUp, null);
        L.RegVar("ActiveVirtualCamera", get_ActiveVirtualCamera, null);
        L.RegVar("IsBlending", get_IsBlending, null);
        L.RegVar("ActiveBlend", get_ActiveBlend, null);
        L.RegVar("CurrentCameraState", get_CurrentCameraState, null);
        L.EndClass();
    }

    // RVA: 0x20F22D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSoloGUIColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ToLua.Push(L, CinemachineBrain.GetSoloGUIColor());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F2438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ManualUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            CinemachineBrain target = (CinemachineBrain)ToLua.CheckObject<CinemachineBrain>(L, 1);
            target.ManualUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F25C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCameraOverride(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 6);
            CinemachineBrain target = (CinemachineBrain)ToLua.CheckObject<CinemachineBrain>(L, 1);
            LuaDLL.lua_pushinteger(L, target.SetCameraOverride((int)LuaDLL.luaL_checknumber(L, 2), (ICinemachineCamera)ToLua.CheckObject<ICinemachineCamera>(L, 3), (ICinemachineCamera)ToLua.CheckObject<ICinemachineCamera>(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F28AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReleaseCameraOverride(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            CinemachineBrain target = (CinemachineBrain)ToLua.CheckObject<CinemachineBrain>(L, 1);
            target.ReleaseCameraOverride((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F2A80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ComputeCurrentBlend(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            CinemachineBrain target = (CinemachineBrain)ToLua.CheckObject<CinemachineBrain>(L, 1);
            CinemachineBlend blend = (CinemachineBlend)ToLua.CheckObject<CinemachineBlend>(L, 2);
            target.ComputeCurrentBlend(ref blend, (int)LuaDLL.luaL_checknumber(L, 3));
            ToLua.PushObject(L, blend);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F2CC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsLive(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count != 2 && count != 3)
                return LuaDLL.luaL_throw(L, "invalid arguments to method: Cinemachine.CinemachineBrain.IsLive");
            var target = (CinemachineBrain)ToLua.CheckObject<CinemachineBrain>(L, 1);
            var camera = (ICinemachineCamera)ToLua.CheckObject<ICinemachineCamera>(L, 2);
            bool dominantChildOnly = count == 3 && LuaDLL.luaL_checkboolean(L, 3);
            LuaDLL.lua_pushboolean(L, target.IsLive(camera, dominantChildOnly));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F30A8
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

    // RVA: 0x20F32EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ShowDebugText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((CinemachineBrain)obj).m_ShowDebugText);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_ShowDebugText on a nil value"); }
    }

    // RVA: 0x20F34B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ShowCameraFrustum(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((CinemachineBrain)obj).m_ShowCameraFrustum);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_ShowCameraFrustum on a nil value"); }
    }

    // RVA: 0x20F367C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_IgnoreTimeScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((CinemachineBrain)obj).m_IgnoreTimeScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_IgnoreTimeScale on a nil value"); }
    }

    // RVA: 0x20F3844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_WorldUpOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((CinemachineBrain)obj).m_WorldUpOverride);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_WorldUpOverride on a nil value"); }
    }

    // RVA: 0x20F39E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_UpdateMethod(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((CinemachineBrain)obj).m_UpdateMethod);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_UpdateMethod on a nil value"); }
    }

    // RVA: 0x20F3BA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_BlendUpdateMethod(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((CinemachineBrain)obj).m_BlendUpdateMethod);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_BlendUpdateMethod on a nil value"); }
    }

    // RVA: 0x20F3D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_DefaultBlend(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((CinemachineBrain)obj).m_DefaultBlend);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_DefaultBlend on a nil value"); }
    }

    // RVA: 0x20F3F04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_CustomBlends(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((CinemachineBrain)obj).m_CustomBlends);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_CustomBlends on a nil value"); }
    }

    // RVA: 0x20F40AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_CameraCutEvent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((CinemachineBrain)obj).m_CameraCutEvent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_CameraCutEvent on a nil value"); }
    }

    // RVA: 0x20F424C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_CameraActivatedEvent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((CinemachineBrain)obj).m_CameraActivatedEvent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_CameraActivatedEvent on a nil value"); }
    }

    // RVA: 0x20F43EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OutputCamera(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((CinemachineBrain)obj).OutputCamera);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index OutputCamera on a nil value"); }
    }

    // RVA: 0x20F45A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SoloCamera(IntPtr L)
    {
        try
        {
            ToLua.PushObject(L, CinemachineBrain.SoloCamera);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F4738
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DefaultWorldUp(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((CinemachineBrain)obj).DefaultWorldUp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index DefaultWorldUp on a nil value"); }
    }

    // RVA: 0x20F48E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ActiveVirtualCamera(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((CinemachineBrain)obj).ActiveVirtualCamera);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ActiveVirtualCamera on a nil value"); }
    }

    // RVA: 0x20F4A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsBlending(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((CinemachineBrain)obj).IsBlending);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index IsBlending on a nil value"); }
    }

    // RVA: 0x20F4C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ActiveBlend(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((CinemachineBrain)obj).ActiveBlend);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index ActiveBlend on a nil value"); }
    }

    // RVA: 0x20F4E18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CurrentCameraState(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((CinemachineBrain)obj).CurrentCameraState);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index CurrentCameraState on a nil value"); }
    }

    // RVA: 0x20F4FDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ShowDebugText(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_ShowDebugText = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_ShowDebugText on a nil value"); }
    }

    // RVA: 0x20F51A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ShowCameraFrustum(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_ShowCameraFrustum = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_ShowCameraFrustum on a nil value"); }
    }

    // RVA: 0x20F5374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_IgnoreTimeScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_IgnoreTimeScale = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_IgnoreTimeScale on a nil value"); }
    }

    // RVA: 0x20F5540
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_WorldUpOverride(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_WorldUpOverride = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_WorldUpOverride on a nil value"); }
    }

    // RVA: 0x20F5728
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_UpdateMethod(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_UpdateMethod = (CinemachineBrain.UpdateMethod)ToLua.CheckObject(L, 2, typeof(CinemachineBrain.UpdateMethod));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_UpdateMethod on a nil value"); }
    }

    // RVA: 0x20F5944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_BlendUpdateMethod(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_BlendUpdateMethod = (CinemachineBrain.BrainUpdateMethod)ToLua.CheckObject(L, 2, typeof(CinemachineBrain.BrainUpdateMethod));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_BlendUpdateMethod on a nil value"); }
    }

    // RVA: 0x20F5B60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_DefaultBlend(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_DefaultBlend = StackTraits<CinemachineBlendDefinition>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_DefaultBlend on a nil value"); }
    }

    // RVA: 0x20F5D4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_CustomBlends(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_CustomBlends = (CinemachineBlenderSettings)ToLua.CheckObject(L, 2, typeof(CinemachineBlenderSettings));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_CustomBlends on a nil value"); }
    }

    // RVA: 0x20F5F54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_CameraCutEvent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_CameraCutEvent = (CinemachineBrain.BrainEvent)ToLua.CheckObject<CinemachineBrain.BrainEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_CameraCutEvent on a nil value"); }
    }

    // RVA: 0x20F613C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_CameraActivatedEvent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((CinemachineBrain)obj).m_CameraActivatedEvent = (CinemachineBrain.VcamActivatedEvent)ToLua.CheckObject<CinemachineBrain.VcamActivatedEvent>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index m_CameraActivatedEvent on a nil value"); }
    }

    // RVA: 0x20F6324
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SoloCamera(IntPtr L)
    {
        try
        {
            CinemachineBrain.SoloCamera = (ICinemachineCamera)ToLua.CheckObject<ICinemachineCamera>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20F6D8C
    public Cinemachine_CinemachineBrainWrap() { }
}
