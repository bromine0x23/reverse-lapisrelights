using System;
using LuaInterface;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class UnityEngine_CameraWrap
{
    // RVA: 0x143C948
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Camera), typeof(Behaviour), null);
        L.RegFunction("Reset", Reset);
        L.RegFunction("ResetTransparencySortSettings", ResetTransparencySortSettings);
        L.RegFunction("ResetAspect", ResetAspect);
        L.RegFunction("ResetCullingMatrix", ResetCullingMatrix);
        L.RegFunction("SetReplacementShader", SetReplacementShader);
        L.RegFunction("ResetReplacementShader", ResetReplacementShader);
        L.RegFunction("GetGateFittedFieldOfView", GetGateFittedFieldOfView);
        L.RegFunction("GetGateFittedLensShift", GetGateFittedLensShift);
        L.RegFunction("SetTargetBuffers", SetTargetBuffers);
        L.RegFunction("ResetWorldToCameraMatrix", ResetWorldToCameraMatrix);
        L.RegFunction("ResetProjectionMatrix", ResetProjectionMatrix);
        L.RegFunction("CalculateObliqueMatrix", CalculateObliqueMatrix);
        L.RegFunction("WorldToScreenPoint", WorldToScreenPoint);
        L.RegFunction("WorldToViewportPoint", WorldToViewportPoint);
        L.RegFunction("ViewportToWorldPoint", ViewportToWorldPoint);
        L.RegFunction("ScreenToWorldPoint", ScreenToWorldPoint);
        L.RegFunction("ScreenToViewportPoint", ScreenToViewportPoint);
        L.RegFunction("ViewportToScreenPoint", ViewportToScreenPoint);
        L.RegFunction("ViewportPointToRay", ViewportPointToRay);
        L.RegFunction("ScreenPointToRay", ScreenPointToRay);
        L.RegFunction("CalculateFrustumCorners", CalculateFrustumCorners);
        L.RegFunction("CalculateProjectionMatrixFromPhysicalProperties", CalculateProjectionMatrixFromPhysicalProperties);
        L.RegFunction("FocalLengthToFieldOfView", FocalLengthToFieldOfView);
        L.RegFunction("FieldOfViewToFocalLength", FieldOfViewToFocalLength);
        L.RegFunction("HorizontalToVerticalFieldOfView", HorizontalToVerticalFieldOfView);
        L.RegFunction("VerticalToHorizontalFieldOfView", VerticalToHorizontalFieldOfView);
        L.RegFunction("GetStereoNonJitteredProjectionMatrix", GetStereoNonJitteredProjectionMatrix);
        L.RegFunction("GetStereoViewMatrix", GetStereoViewMatrix);
        L.RegFunction("CopyStereoDeviceProjectionMatrixToNonJittered", CopyStereoDeviceProjectionMatrixToNonJittered);
        L.RegFunction("GetStereoProjectionMatrix", GetStereoProjectionMatrix);
        L.RegFunction("SetStereoProjectionMatrix", SetStereoProjectionMatrix);
        L.RegFunction("ResetStereoProjectionMatrices", ResetStereoProjectionMatrices);
        L.RegFunction("SetStereoViewMatrix", SetStereoViewMatrix);
        L.RegFunction("ResetStereoViewMatrices", ResetStereoViewMatrices);
        L.RegFunction("GetAllCameras", GetAllCameras);
        L.RegFunction("RenderToCubemap", RenderToCubemap);
        L.RegFunction("Render", Render);
        L.RegFunction("RenderWithShader", RenderWithShader);
        L.RegFunction("RenderDontRestore", RenderDontRestore);
        L.RegFunction("SetupCurrent", SetupCurrent);
        L.RegFunction("CopyFrom", CopyFrom);
        L.RegFunction("RemoveCommandBuffers", RemoveCommandBuffers);
        L.RegFunction("RemoveAllCommandBuffers", RemoveAllCommandBuffers);
        L.RegFunction("AddCommandBuffer", AddCommandBuffer);
        L.RegFunction("AddCommandBufferAsync", AddCommandBufferAsync);
        L.RegFunction("RemoveCommandBuffer", RemoveCommandBuffer);
        L.RegFunction("GetCommandBuffers", GetCommandBuffers);
        L.RegFunction("TryGetCullingParameters", TryGetCullingParameters);
        L.RegFunction("DOTogglePause", DOTogglePause);
        L.RegFunction("DOSmoothRewind", DOSmoothRewind);
        L.RegFunction("DORewind", DORewind);
        L.RegFunction("DORestart", DORestart);
        L.RegFunction("DOPlayForward", DOPlayForward);
        L.RegFunction("DOPlayBackwards", DOPlayBackwards);
        L.RegFunction("DOPlay", DOPlay);
        L.RegFunction("DOPause", DOPause);
        L.RegFunction("DOGoto", DOGoto);
        L.RegFunction("DOFlip", DOFlip);
        L.RegFunction("DOKill", DOKill);
        L.RegFunction("DOComplete", DOComplete);
        L.RegFunction("DOShakeRotation", DOShakeRotation);
        L.RegFunction("DOShakePosition", DOShakePosition);
        L.RegFunction("DORect", DORect);
        L.RegFunction("DOPixelRect", DOPixelRect);
        L.RegFunction("DOOrthoSize", DOOrthoSize);
        L.RegFunction("DONearClipPlane", DONearClipPlane);
        L.RegFunction("DOFieldOfView", DOFieldOfView);
        L.RegFunction("DOFarClipPlane", DOFarClipPlane);
        L.RegFunction("DOColor", DOColor);
        L.RegFunction("DOAspect", DOAspect);
        L.RegFunction("New", _CreateUnityEngine_Camera);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("onPreCull", get_onPreCull, set_onPreCull);
        L.RegVar("onPreRender", get_onPreRender, set_onPreRender);
        L.RegVar("onPostRender", get_onPostRender, set_onPostRender);
        L.RegVar("nearClipPlane", get_nearClipPlane, set_nearClipPlane);
        L.RegVar("farClipPlane", get_farClipPlane, set_farClipPlane);
        L.RegVar("fieldOfView", get_fieldOfView, set_fieldOfView);
        L.RegVar("renderingPath", get_renderingPath, set_renderingPath);
        L.RegVar("actualRenderingPath", get_actualRenderingPath, null);
        L.RegVar("allowHDR", get_allowHDR, set_allowHDR);
        L.RegVar("allowMSAA", get_allowMSAA, set_allowMSAA);
        L.RegVar("allowDynamicResolution", get_allowDynamicResolution, set_allowDynamicResolution);
        L.RegVar("forceIntoRenderTexture", get_forceIntoRenderTexture, set_forceIntoRenderTexture);
        L.RegVar("orthographicSize", get_orthographicSize, set_orthographicSize);
        L.RegVar("orthographic", get_orthographic, set_orthographic);
        L.RegVar("opaqueSortMode", get_opaqueSortMode, set_opaqueSortMode);
        L.RegVar("transparencySortMode", get_transparencySortMode, set_transparencySortMode);
        L.RegVar("transparencySortAxis", get_transparencySortAxis, set_transparencySortAxis);
        L.RegVar("depth", get_depth, set_depth);
        L.RegVar("aspect", get_aspect, set_aspect);
        L.RegVar("velocity", get_velocity, null);
        L.RegVar("cullingMask", get_cullingMask, set_cullingMask);
        L.RegVar("eventMask", get_eventMask, set_eventMask);
        L.RegVar("layerCullSpherical", get_layerCullSpherical, set_layerCullSpherical);
        L.RegVar("cameraType", get_cameraType, set_cameraType);
        L.RegVar("overrideSceneCullingMask", get_overrideSceneCullingMask, set_overrideSceneCullingMask);
        L.RegVar("layerCullDistances", get_layerCullDistances, set_layerCullDistances);
        L.RegVar("useOcclusionCulling", get_useOcclusionCulling, set_useOcclusionCulling);
        L.RegVar("cullingMatrix", get_cullingMatrix, set_cullingMatrix);
        L.RegVar("backgroundColor", get_backgroundColor, set_backgroundColor);
        L.RegVar("clearFlags", get_clearFlags, set_clearFlags);
        L.RegVar("depthTextureMode", get_depthTextureMode, set_depthTextureMode);
        L.RegVar("clearStencilAfterLightingPass", get_clearStencilAfterLightingPass, set_clearStencilAfterLightingPass);
        L.RegVar("usePhysicalProperties", get_usePhysicalProperties, set_usePhysicalProperties);
        L.RegVar("sensorSize", get_sensorSize, set_sensorSize);
        L.RegVar("lensShift", get_lensShift, set_lensShift);
        L.RegVar("focalLength", get_focalLength, set_focalLength);
        L.RegVar("gateFit", get_gateFit, set_gateFit);
        L.RegVar("rect", get_rect, set_rect);
        L.RegVar("pixelRect", get_pixelRect, set_pixelRect);
        L.RegVar("pixelWidth", get_pixelWidth, null);
        L.RegVar("pixelHeight", get_pixelHeight, null);
        L.RegVar("scaledPixelWidth", get_scaledPixelWidth, null);
        L.RegVar("scaledPixelHeight", get_scaledPixelHeight, null);
        L.RegVar("targetTexture", get_targetTexture, set_targetTexture);
        L.RegVar("activeTexture", get_activeTexture, null);
        L.RegVar("targetDisplay", get_targetDisplay, set_targetDisplay);
        L.RegVar("cameraToWorldMatrix", get_cameraToWorldMatrix, null);
        L.RegVar("worldToCameraMatrix", get_worldToCameraMatrix, set_worldToCameraMatrix);
        L.RegVar("projectionMatrix", get_projectionMatrix, set_projectionMatrix);
        L.RegVar("nonJitteredProjectionMatrix", get_nonJitteredProjectionMatrix, set_nonJitteredProjectionMatrix);
        L.RegVar("useJitteredProjectionMatrixForTransparentRendering", get_useJitteredProjectionMatrixForTransparentRendering, set_useJitteredProjectionMatrixForTransparentRendering);
        L.RegVar("previousViewProjectionMatrix", get_previousViewProjectionMatrix, null);
        L.RegVar("main", get_main, null);
        L.RegVar("current", get_current, null);
        L.RegVar("scene", get_scene, set_scene);
        L.RegVar("stereoEnabled", get_stereoEnabled, null);
        L.RegVar("stereoSeparation", get_stereoSeparation, set_stereoSeparation);
        L.RegVar("stereoConvergence", get_stereoConvergence, set_stereoConvergence);
        L.RegVar("areVRStereoViewMatricesWithinSingleCullTolerance", get_areVRStereoViewMatricesWithinSingleCullTolerance, null);
        L.RegVar("stereoTargetEye", get_stereoTargetEye, set_stereoTargetEye);
        L.RegVar("stereoActiveEye", get_stereoActiveEye, null);
        L.RegVar("allCamerasCount", get_allCamerasCount, null);
        L.RegVar("allCameras", get_allCameras, null);
        L.RegVar("commandBufferCount", get_commandBufferCount, null);
        L.RegFunction("CameraCallback", UnityEngine_Camera_CameraCallback);
        L.EndClass();
    }

    // RVA: 0x1423F90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Camera(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Camera.New");
            ToLua.PushSealed(L, new Camera());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1424150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Reset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.Reset();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14242F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetTransparencySortSettings(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetTransparencySortSettings();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14244A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetAspect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetAspect();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1424648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetCullingMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetCullingMatrix();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14247F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetReplacementShader(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.SetReplacementShader((Shader)ToLua.CheckObject(L, 2, typeof(Shader)), ToLua.CheckString(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1424A1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetReplacementShader(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetReplacementShader();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1424BC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGateFittedFieldOfView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushnumber(L, target.GetGateFittedFieldOfView());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1424DB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetGateFittedLensShift(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.Push(L, target.GetGateFittedLensShift());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1424F70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTargetBuffers(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<RenderBuffer, RenderBuffer>(L, 2))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                target.SetTargetBuffers(StackTraits<RenderBuffer>.To(L, 2), StackTraits<RenderBuffer>.To(L, 3));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<RenderBuffer[], RenderBuffer>(L, 2))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                target.SetTargetBuffers(ToLua.ToStructArray<RenderBuffer>(L, 2), StackTraits<RenderBuffer>.To(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.SetTargetBuffers");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14253F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetWorldToCameraMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetWorldToCameraMatrix();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142559C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetProjectionMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetProjectionMatrix();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1425744
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateObliqueMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushValue(L, target.CalculateObliqueMatrix(ToLua.ToVector4(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1425944
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WorldToScreenPoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.WorldToScreenPoint(ToLua.ToVector3(L, 2), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 3, typeof(Camera.MonoOrStereoscopicEye))));
                return 1;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.WorldToScreenPoint(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.WorldToScreenPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1425D0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WorldToViewportPoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.WorldToViewportPoint(ToLua.ToVector3(L, 2), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 3, typeof(Camera.MonoOrStereoscopicEye))));
                return 1;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.WorldToViewportPoint(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.WorldToViewportPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14260D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ViewportToWorldPoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ViewportToWorldPoint(ToLua.ToVector3(L, 2), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 3, typeof(Camera.MonoOrStereoscopicEye))));
                return 1;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ViewportToWorldPoint(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.ViewportToWorldPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142649C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenToWorldPoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ScreenToWorldPoint(ToLua.ToVector3(L, 2), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 3, typeof(Camera.MonoOrStereoscopicEye))));
                return 1;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ScreenToWorldPoint(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.ScreenToWorldPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1426864
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenToViewportPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.Push(L, target.ScreenToViewportPoint(ToLua.ToVector3(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1426A44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ViewportToScreenPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.Push(L, target.ViewportToScreenPoint(ToLua.ToVector3(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1426C24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ViewportPointToRay(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ViewportPointToRay(ToLua.ToVector3(L, 2), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 3, typeof(Camera.MonoOrStereoscopicEye))));
                return 1;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ViewportPointToRay(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.ViewportPointToRay");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1427014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ScreenPointToRay(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ScreenPointToRay(ToLua.ToVector3(L, 2), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 3, typeof(Camera.MonoOrStereoscopicEye))));
                return 1;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.Push(L, target.ScreenPointToRay(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.ScreenPointToRay");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1427404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateFrustumCorners(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.CalculateFrustumCorners(StackTraits<Rect>.Check(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 4, typeof(Camera.MonoOrStereoscopicEye)), ToLua.CheckStructArray<Vector3>(L, 5));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142771C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateProjectionMatrixFromPhysicalProperties(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 7)
            {
                Camera.CalculateProjectionMatrixFromPhysicalProperties(out Matrix4x4 output, (float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector2(L, 3), ToLua.ToVector2(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), StackTraits<Camera.GateFitParameters>.Check(L, 7));
                ToLua.PushValue(L, output);
                return 1;
            }
            if (count == 6)
            {
                Camera.CalculateProjectionMatrixFromPhysicalProperties(out Matrix4x4 output, (float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector2(L, 3), ToLua.ToVector2(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), default(Camera.GateFitParameters));
                ToLua.PushValue(L, output);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.CalculateProjectionMatrixFromPhysicalProperties");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1427B50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FocalLengthToFieldOfView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushnumber(L, Camera.FocalLengthToFieldOfView((float)LuaDLL.luaL_checknumber(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1427CF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FieldOfViewToFocalLength(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushnumber(L, Camera.FieldOfViewToFocalLength((float)LuaDLL.luaL_checknumber(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1427EA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HorizontalToVerticalFieldOfView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushnumber(L, Camera.HorizontalToVerticalFieldOfView((float)LuaDLL.luaL_checknumber(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1428048
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int VerticalToHorizontalFieldOfView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushnumber(L, Camera.VerticalToHorizontalFieldOfView((float)LuaDLL.luaL_checknumber(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14281F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetStereoNonJitteredProjectionMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushValue(L, target.GetStereoNonJitteredProjectionMatrix((Camera.StereoscopicEye)ToLua.CheckObject(L, 2, typeof(Camera.StereoscopicEye))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1428440
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetStereoViewMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushValue(L, target.GetStereoViewMatrix((Camera.StereoscopicEye)ToLua.CheckObject(L, 2, typeof(Camera.StereoscopicEye))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1428690
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyStereoDeviceProjectionMatrixToNonJittered(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.CopyStereoDeviceProjectionMatrixToNonJittered((Camera.StereoscopicEye)ToLua.CheckObject(L, 2, typeof(Camera.StereoscopicEye)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14288AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetStereoProjectionMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushValue(L, target.GetStereoProjectionMatrix((Camera.StereoscopicEye)ToLua.CheckObject(L, 2, typeof(Camera.StereoscopicEye))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1428AFC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetStereoProjectionMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.SetStereoProjectionMatrix((Camera.StereoscopicEye)ToLua.CheckObject(L, 2, typeof(Camera.StereoscopicEye)), StackTraits<Matrix4x4>.Check(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1428D9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetStereoProjectionMatrices(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetStereoProjectionMatrices();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1428F44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetStereoViewMatrix(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.SetStereoViewMatrix((Camera.StereoscopicEye)ToLua.CheckObject(L, 2, typeof(Camera.StereoscopicEye)), StackTraits<Matrix4x4>.Check(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14291E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetStereoViewMatrices(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.ResetStereoViewMatrices();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142938C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAllCameras(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushinteger(L, Camera.GetAllCameras(ToLua.CheckObjectArray<Camera>(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1429510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RenderToCubemap(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushboolean(L, target.RenderToCubemap((RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (Camera.MonoOrStereoscopicEye)ToLua.CheckObject(L, 4, typeof(Camera.MonoOrStereoscopicEye))));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Cubemap, int>(L, 2))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushboolean(L, target.RenderToCubemap((Cubemap)ToLua.ToObject(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Cubemap>(L, 2))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushboolean(L, target.RenderToCubemap((Cubemap)ToLua.ToObject(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<RenderTexture, int>(L, 2))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushboolean(L, target.RenderToCubemap((RenderTexture)ToLua.ToObject(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<RenderTexture>(L, 2))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushboolean(L, target.RenderToCubemap((RenderTexture)ToLua.ToObject(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.RenderToCubemap");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1429E84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Render(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.Render();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142A02C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RenderWithShader(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.RenderWithShader((Shader)ToLua.CheckObject(L, 2, typeof(Shader)), ToLua.CheckString(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142A258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RenderDontRestore(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.RenderDontRestore();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142A400
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetupCurrent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera.SetupCurrent((Camera)ToLua.CheckObject(L, 1, typeof(Camera)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142A5A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CopyFrom(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.CopyFrom((Camera)ToLua.CheckObject(L, 2, typeof(Camera)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142A7A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveCommandBuffers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.RemoveCommandBuffers((CameraEvent)ToLua.CheckObject(L, 2, typeof(CameraEvent)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142A9C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllCommandBuffers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.RemoveAllCommandBuffers();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142AB68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCommandBuffer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.AddCommandBuffer((CameraEvent)ToLua.CheckObject(L, 2, typeof(CameraEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142ADE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCommandBufferAsync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.AddCommandBufferAsync((CameraEvent)ToLua.CheckObject(L, 2, typeof(CameraEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3), (ComputeQueueType)ToLua.CheckObject(L, 4, typeof(ComputeQueueType)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142B0D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveCommandBuffer(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            target.RemoveCommandBuffer((CameraEvent)ToLua.CheckObject(L, 2, typeof(CameraEvent)), (CommandBuffer)ToLua.CheckObject<CommandBuffer>(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142B350
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCommandBuffers(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.Push(L, target.GetCommandBuffers((CameraEvent)ToLua.CheckObject(L, 2, typeof(CameraEvent))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142B584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TryGetCullingParameters(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                bool ok = target.TryGetCullingParameters(LuaDLL.luaL_checkboolean(L, 2), out ScriptableCullingParameters output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.PushValue(L, output);
                return 2;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                bool ok = target.TryGetCullingParameters(out ScriptableCullingParameters output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.PushValue(L, output);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.TryGetCullingParameters");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142B968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushinteger(L, target.DOTogglePause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142BB48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOSmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushinteger(L, target.DOSmoothRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142BD28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DORewind(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DORewind());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.DORewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142C074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORestart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DORestart(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DORestart());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.DORestart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142C3C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushinteger(L, target.DOPlayForward());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142C5A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushinteger(L, target.DOPlayBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142C780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushinteger(L, target.DOPlay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142C960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushinteger(L, target.DOPause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142CB40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOGoto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.DOGoto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142CED8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFlip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            LuaDLL.lua_pushinteger(L, target.DOFlip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142D0B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DOKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DOKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.DOKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142D404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOComplete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DOComplete(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                LuaDLL.lua_pushinteger(L, target.DOComplete());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.DOComplete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142D750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOShakeRotation(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<float, int, float, bool>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<float, int>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<float, int, float>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, int, float, bool>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, int>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, int, float>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.DOShakeRotation");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142E6CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOShakePosition(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<float, int, float, bool>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<float, int>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<float, int, float>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, int, float, bool>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, int>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, int, float>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3>(L, 3))
            {
                Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Camera.DOShakePosition");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142F648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DORect(StackTraits<Rect>.Check(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142F8D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPixelRect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DOPixelRect(StackTraits<Rect>.Check(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142FB68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOOrthoSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DOOrthoSize((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142FD98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DONearClipPlane(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DONearClipPlane((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x142FFC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFieldOfView(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DOFieldOfView((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14301F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFarClipPlane(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DOFarClipPlane((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1430428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOColor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DOColor(ToLua.ToColor(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1430678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOAspect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Camera target = (Camera)ToLua.CheckObject(L, 1, typeof(Camera));
            ToLua.PushObject(L, target.DOAspect((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14308A8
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

    // RVA: 0x1430AEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onPreCull(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Camera.onPreCull);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1430C24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onPreRender(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Camera.onPreRender);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1430D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onPostRender(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Camera.onPostRender);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1430E94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_nearClipPlane(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).nearClipPlane);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index nearClipPlane on a nil value"); }
    }

    // RVA: 0x1431058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_farClipPlane(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).farClipPlane);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index farClipPlane on a nil value"); }
    }

    // RVA: 0x143121C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fieldOfView(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).fieldOfView);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fieldOfView on a nil value"); }
    }

    // RVA: 0x14313E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderingPath(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).renderingPath);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderingPath on a nil value"); }
    }

    // RVA: 0x1431590
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_actualRenderingPath(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).actualRenderingPath);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index actualRenderingPath on a nil value"); }
    }

    // RVA: 0x1431740
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowHDR(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).allowHDR);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowHDR on a nil value"); }
    }

    // RVA: 0x14318F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowMSAA(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).allowMSAA);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowMSAA on a nil value"); }
    }

    // RVA: 0x1431AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allowDynamicResolution(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).allowDynamicResolution);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowDynamicResolution on a nil value"); }
    }

    // RVA: 0x1431C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forceIntoRenderTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).forceIntoRenderTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index forceIntoRenderTexture on a nil value"); }
    }

    // RVA: 0x1431E20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_orthographicSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).orthographicSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index orthographicSize on a nil value"); }
    }

    // RVA: 0x1431FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_orthographic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).orthographic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index orthographic on a nil value"); }
    }

    // RVA: 0x143219C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_opaqueSortMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).opaqueSortMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index opaqueSortMode on a nil value"); }
    }

    // RVA: 0x143234C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transparencySortMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).transparencySortMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index transparencySortMode on a nil value"); }
    }

    // RVA: 0x14324FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transparencySortAxis(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).transparencySortAxis);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index transparencySortAxis on a nil value"); }
    }

    // RVA: 0x143268C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_depth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).depth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index depth on a nil value"); }
    }

    // RVA: 0x1432850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_aspect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).aspect);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index aspect on a nil value"); }
    }

    // RVA: 0x1432A14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).velocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x1432BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cullingMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).cullingMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMask on a nil value"); }
    }

    // RVA: 0x1432D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_eventMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).eventMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index eventMask on a nil value"); }
    }

    // RVA: 0x1432F14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layerCullSpherical(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).layerCullSpherical);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layerCullSpherical on a nil value"); }
    }

    // RVA: 0x14330CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cameraType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).cameraType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cameraType on a nil value"); }
    }

    // RVA: 0x143327C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_overrideSceneCullingMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.tolua_pushuint64(L, ((Camera)obj).overrideSceneCullingMask);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index overrideSceneCullingMask on a nil value"); }
    }

    // RVA: 0x1433434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layerCullDistances(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).layerCullDistances);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layerCullDistances on a nil value"); }
    }

    // RVA: 0x14335C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useOcclusionCulling(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).useOcclusionCulling);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useOcclusionCulling on a nil value"); }
    }

    // RVA: 0x1433780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cullingMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).cullingMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMatrix on a nil value"); }
    }

    // RVA: 0x1433930
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_backgroundColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).backgroundColor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index backgroundColor on a nil value"); }
    }

    // RVA: 0x1433AC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clearFlags(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).clearFlags);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clearFlags on a nil value"); }
    }

    // RVA: 0x1433C70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_depthTextureMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).depthTextureMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index depthTextureMode on a nil value"); }
    }

    // RVA: 0x1433E20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clearStencilAfterLightingPass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).clearStencilAfterLightingPass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clearStencilAfterLightingPass on a nil value"); }
    }

    // RVA: 0x1433FD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_usePhysicalProperties(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).usePhysicalProperties);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index usePhysicalProperties on a nil value"); }
    }

    // RVA: 0x1434190
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sensorSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).sensorSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sensorSize on a nil value"); }
    }

    // RVA: 0x1434320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lensShift(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).lensShift);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lensShift on a nil value"); }
    }

    // RVA: 0x14344B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_focalLength(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).focalLength);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index focalLength on a nil value"); }
    }

    // RVA: 0x1434674
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gateFit(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).gateFit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index gateFit on a nil value"); }
    }

    // RVA: 0x1434824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).rect);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rect on a nil value"); }
    }

    // RVA: 0x14349BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelRect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).pixelRect);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pixelRect on a nil value"); }
    }

    // RVA: 0x1434B54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).pixelWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pixelWidth on a nil value"); }
    }

    // RVA: 0x1434D0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).pixelHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pixelHeight on a nil value"); }
    }

    // RVA: 0x1434EC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scaledPixelWidth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).scaledPixelWidth);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scaledPixelWidth on a nil value"); }
    }

    // RVA: 0x143507C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scaledPixelHeight(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).scaledPixelHeight);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scaledPixelHeight on a nil value"); }
    }

    // RVA: 0x1435234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).targetTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetTexture on a nil value"); }
    }

    // RVA: 0x14353C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_activeTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).activeTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index activeTexture on a nil value"); }
    }

    // RVA: 0x143555C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_targetDisplay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).targetDisplay);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetDisplay on a nil value"); }
    }

    // RVA: 0x1435714
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_cameraToWorldMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).cameraToWorldMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cameraToWorldMatrix on a nil value"); }
    }

    // RVA: 0x14358C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_worldToCameraMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).worldToCameraMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index worldToCameraMatrix on a nil value"); }
    }

    // RVA: 0x1435A74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_projectionMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).projectionMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index projectionMatrix on a nil value"); }
    }

    // RVA: 0x1435C24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_nonJitteredProjectionMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).nonJitteredProjectionMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index nonJitteredProjectionMatrix on a nil value"); }
    }

    // RVA: 0x1435DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useJitteredProjectionMatrixForTransparentRendering(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).useJitteredProjectionMatrixForTransparentRendering);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useJitteredProjectionMatrixForTransparentRendering on a nil value"); }
    }

    // RVA: 0x1435F8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_previousViewProjectionMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).previousViewProjectionMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index previousViewProjectionMatrix on a nil value"); }
    }

    // RVA: 0x143613C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_main(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Camera.main);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1436274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_current(IntPtr L)
    {
        try
        {
            ToLua.PushSealed(L, Camera.current);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14363AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_scene(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Camera)obj).scene);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scene on a nil value"); }
    }

    // RVA: 0x1436548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stereoEnabled(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).stereoEnabled);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoEnabled on a nil value"); }
    }

    // RVA: 0x1436700
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stereoSeparation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).stereoSeparation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoSeparation on a nil value"); }
    }

    // RVA: 0x14368C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stereoConvergence(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Camera)obj).stereoConvergence);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoConvergence on a nil value"); }
    }

    // RVA: 0x1436A88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_areVRStereoViewMatricesWithinSingleCullTolerance(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Camera)obj).areVRStereoViewMatricesWithinSingleCullTolerance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index areVRStereoViewMatricesWithinSingleCullTolerance on a nil value"); }
    }

    // RVA: 0x1436C40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stereoTargetEye(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).stereoTargetEye);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoTargetEye on a nil value"); }
    }

    // RVA: 0x1436DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stereoActiveEye(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Camera)obj).stereoActiveEye);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoActiveEye on a nil value"); }
    }

    // RVA: 0x1436FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allCamerasCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, Camera.allCamerasCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14370D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_allCameras(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Camera.allCameras);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1437200
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_commandBufferCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Camera)obj).commandBufferCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index commandBufferCount on a nil value"); }
    }

    // RVA: 0x14373B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onPreCull(IntPtr L)
    {
        try
        {
            Camera.onPreCull = (Camera.CameraCallback)ToLua.CheckDelegate<Camera.CameraCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x143751C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onPreRender(IntPtr L)
    {
        try
        {
            Camera.onPreRender = (Camera.CameraCallback)ToLua.CheckDelegate<Camera.CameraCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1437680
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onPostRender(IntPtr L)
    {
        try
        {
            Camera.onPostRender = (Camera.CameraCallback)ToLua.CheckDelegate<Camera.CameraCallback>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14377E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_nearClipPlane(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).nearClipPlane = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index nearClipPlane on a nil value"); }
    }

    // RVA: 0x143799C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_farClipPlane(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).farClipPlane = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index farClipPlane on a nil value"); }
    }

    // RVA: 0x1437B54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fieldOfView(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).fieldOfView = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index fieldOfView on a nil value"); }
    }

    // RVA: 0x1437D0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderingPath(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).renderingPath = (RenderingPath)ToLua.CheckObject(L, 2, typeof(RenderingPath));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index renderingPath on a nil value"); }
    }

    // RVA: 0x1437F14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowHDR(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).allowHDR = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowHDR on a nil value"); }
    }

    // RVA: 0x14380CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowMSAA(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).allowMSAA = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowMSAA on a nil value"); }
    }

    // RVA: 0x1438284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_allowDynamicResolution(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).allowDynamicResolution = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index allowDynamicResolution on a nil value"); }
    }

    // RVA: 0x143843C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_forceIntoRenderTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).forceIntoRenderTexture = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index forceIntoRenderTexture on a nil value"); }
    }

    // RVA: 0x14385F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_orthographicSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).orthographicSize = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index orthographicSize on a nil value"); }
    }

    // RVA: 0x14387AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_orthographic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).orthographic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index orthographic on a nil value"); }
    }

    // RVA: 0x1438964
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_opaqueSortMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).opaqueSortMode = (OpaqueSortMode)ToLua.CheckObject(L, 2, typeof(OpaqueSortMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index opaqueSortMode on a nil value"); }
    }

    // RVA: 0x1438B6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_transparencySortMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).transparencySortMode = (TransparencySortMode)ToLua.CheckObject(L, 2, typeof(TransparencySortMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index transparencySortMode on a nil value"); }
    }

    // RVA: 0x1438D74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_transparencySortAxis(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).transparencySortAxis = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index transparencySortAxis on a nil value"); }
    }

    // RVA: 0x1438F04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_depth(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).depth = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index depth on a nil value"); }
    }

    // RVA: 0x14390BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_aspect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).aspect = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index aspect on a nil value"); }
    }

    // RVA: 0x1439274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cullingMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).cullingMask = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMask on a nil value"); }
    }

    // RVA: 0x143942C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_eventMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).eventMask = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index eventMask on a nil value"); }
    }

    // RVA: 0x14395E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_layerCullSpherical(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).layerCullSpherical = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layerCullSpherical on a nil value"); }
    }

    // RVA: 0x143979C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cameraType(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).cameraType = (CameraType)ToLua.CheckObject(L, 2, typeof(CameraType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cameraType on a nil value"); }
    }

    // RVA: 0x14399A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_overrideSceneCullingMask(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).overrideSceneCullingMask = LuaDLL.tolua_checkuint64(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index overrideSceneCullingMask on a nil value"); }
    }

    // RVA: 0x1439B60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_layerCullDistances(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).layerCullDistances = ToLua.CheckNumberArray<float>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index layerCullDistances on a nil value"); }
    }

    // RVA: 0x1439D00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useOcclusionCulling(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).useOcclusionCulling = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useOcclusionCulling on a nil value"); }
    }

    // RVA: 0x1439EB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_cullingMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).cullingMatrix = StackTraits<Matrix4x4>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index cullingMatrix on a nil value"); }
    }

    // RVA: 0x143A0B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_backgroundColor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).backgroundColor = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index backgroundColor on a nil value"); }
    }

    // RVA: 0x143A244
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clearFlags(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).clearFlags = (CameraClearFlags)ToLua.CheckObject(L, 2, typeof(CameraClearFlags));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clearFlags on a nil value"); }
    }

    // RVA: 0x143A44C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_depthTextureMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).depthTextureMode = (DepthTextureMode)ToLua.CheckObject(L, 2, typeof(DepthTextureMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index depthTextureMode on a nil value"); }
    }

    // RVA: 0x143A654
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clearStencilAfterLightingPass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).clearStencilAfterLightingPass = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index clearStencilAfterLightingPass on a nil value"); }
    }

    // RVA: 0x143A80C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_usePhysicalProperties(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).usePhysicalProperties = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index usePhysicalProperties on a nil value"); }
    }

    // RVA: 0x143A9C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sensorSize(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).sensorSize = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sensorSize on a nil value"); }
    }

    // RVA: 0x143AB54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lensShift(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).lensShift = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lensShift on a nil value"); }
    }

    // RVA: 0x143ACE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_focalLength(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).focalLength = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index focalLength on a nil value"); }
    }

    // RVA: 0x143AE9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_gateFit(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).gateFit = (Camera.GateFitMode)ToLua.CheckObject(L, 2, typeof(Camera.GateFitMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index gateFit on a nil value"); }
    }

    // RVA: 0x143B0A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).rect = StackTraits<Rect>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rect on a nil value"); }
    }

    // RVA: 0x143B278
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pixelRect(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).pixelRect = StackTraits<Rect>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index pixelRect on a nil value"); }
    }

    // RVA: 0x143B44C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetTexture(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).targetTexture = (RenderTexture)ToLua.CheckObject<RenderTexture>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetTexture on a nil value"); }
    }

    // RVA: 0x143B62C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_targetDisplay(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).targetDisplay = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index targetDisplay on a nil value"); }
    }

    // RVA: 0x143B7E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_worldToCameraMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).worldToCameraMatrix = StackTraits<Matrix4x4>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index worldToCameraMatrix on a nil value"); }
    }

    // RVA: 0x143B9E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_projectionMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).projectionMatrix = StackTraits<Matrix4x4>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index projectionMatrix on a nil value"); }
    }

    // RVA: 0x143BBDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_nonJitteredProjectionMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).nonJitteredProjectionMatrix = StackTraits<Matrix4x4>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index nonJitteredProjectionMatrix on a nil value"); }
    }

    // RVA: 0x143BDD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useJitteredProjectionMatrixForTransparentRendering(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).useJitteredProjectionMatrixForTransparentRendering = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useJitteredProjectionMatrixForTransparentRendering on a nil value"); }
    }

    // RVA: 0x143BF90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_scene(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).scene = StackTraits<Scene>.Check(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index scene on a nil value"); }
    }

    // RVA: 0x143C168
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stereoSeparation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).stereoSeparation = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoSeparation on a nil value"); }
    }

    // RVA: 0x143C320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stereoConvergence(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).stereoConvergence = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoConvergence on a nil value"); }
    }

    // RVA: 0x143C4D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stereoTargetEye(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Camera)obj).stereoTargetEye = (StereoTargetEyeMask)ToLua.CheckObject(L, 2, typeof(StereoTargetEyeMask));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index stereoTargetEye on a nil value"); }
    }

    // RVA: 0x143C6E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnityEngine_Camera_CameraCallback(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            LuaFunction func = ToLua.CheckLuaFunction(L, 1);
            if (count == 1)
            {
                ToLua.Push(L, DelegateTraits<Camera.CameraCallback>.Create(func));
            }
            else
            {
                LuaTable table = ToLua.CheckLuaTable(L, 2);
                ToLua.Push(L, DelegateTraits<Camera.CameraCallback>.Create(func, table));
            }
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x143F430
    public UnityEngine_CameraWrap() { }
}
