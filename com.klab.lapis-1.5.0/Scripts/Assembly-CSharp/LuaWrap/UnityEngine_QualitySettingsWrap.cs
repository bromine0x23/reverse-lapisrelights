using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Rendering;

public class UnityEngine_QualitySettingsWrap
{
    // RVA: 0x23ADEE4
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("QualitySettings");
        L.RegFunction("IncreaseLevel", IncreaseLevel);
        L.RegFunction("DecreaseLevel", DecreaseLevel);
        L.RegFunction("SetQualityLevel", SetQualityLevel);
        L.RegFunction("GetRenderPipelineAssetAt", GetRenderPipelineAssetAt);
        L.RegFunction("GetQualityLevel", GetQualityLevel);
        L.RegFunction("__eq", op_Equality);
        L.RegVar("pixelLightCount", get_pixelLightCount, set_pixelLightCount);
        L.RegVar("shadows", get_shadows, set_shadows);
        L.RegVar("shadowProjection", get_shadowProjection, set_shadowProjection);
        L.RegVar("shadowCascades", get_shadowCascades, set_shadowCascades);
        L.RegVar("shadowDistance", get_shadowDistance, set_shadowDistance);
        L.RegVar("shadowResolution", get_shadowResolution, set_shadowResolution);
        L.RegVar("shadowmaskMode", get_shadowmaskMode, set_shadowmaskMode);
        L.RegVar("shadowNearPlaneOffset", get_shadowNearPlaneOffset, set_shadowNearPlaneOffset);
        L.RegVar("shadowCascade2Split", get_shadowCascade2Split, set_shadowCascade2Split);
        L.RegVar("shadowCascade4Split", get_shadowCascade4Split, set_shadowCascade4Split);
        L.RegVar("lodBias", get_lodBias, set_lodBias);
        L.RegVar("anisotropicFiltering", get_anisotropicFiltering, set_anisotropicFiltering);
        L.RegVar("masterTextureLimit", get_masterTextureLimit, set_masterTextureLimit);
        L.RegVar("maximumLODLevel", get_maximumLODLevel, set_maximumLODLevel);
        L.RegVar("particleRaycastBudget", get_particleRaycastBudget, set_particleRaycastBudget);
        L.RegVar("softParticles", get_softParticles, set_softParticles);
        L.RegVar("softVegetation", get_softVegetation, set_softVegetation);
        L.RegVar("vSyncCount", get_vSyncCount, set_vSyncCount);
        L.RegVar("antiAliasing", get_antiAliasing, set_antiAliasing);
        L.RegVar("asyncUploadTimeSlice", get_asyncUploadTimeSlice, set_asyncUploadTimeSlice);
        L.RegVar("asyncUploadBufferSize", get_asyncUploadBufferSize, set_asyncUploadBufferSize);
        L.RegVar("asyncUploadPersistentBuffer", get_asyncUploadPersistentBuffer, set_asyncUploadPersistentBuffer);
        L.RegVar("realtimeReflectionProbes", get_realtimeReflectionProbes, set_realtimeReflectionProbes);
        L.RegVar("billboardsFaceCameraPosition", get_billboardsFaceCameraPosition, set_billboardsFaceCameraPosition);
        L.RegVar("resolutionScalingFixedDPIFactor", get_resolutionScalingFixedDPIFactor, set_resolutionScalingFixedDPIFactor);
        L.RegVar("renderPipeline", get_renderPipeline, set_renderPipeline);
        L.RegVar("skinWeights", get_skinWeights, set_skinWeights);
        L.RegVar("streamingMipmapsActive", get_streamingMipmapsActive, set_streamingMipmapsActive);
        L.RegVar("streamingMipmapsMemoryBudget", get_streamingMipmapsMemoryBudget, set_streamingMipmapsMemoryBudget);
        L.RegVar("streamingMipmapsAddAllCameras", get_streamingMipmapsAddAllCameras, set_streamingMipmapsAddAllCameras);
        L.RegVar("streamingMipmapsMaxFileIORequests", get_streamingMipmapsMaxFileIORequests, set_streamingMipmapsMaxFileIORequests);
        L.RegVar("maxQueuedFrames", get_maxQueuedFrames, set_maxQueuedFrames);
        L.RegVar("names", get_names, null);
        L.RegVar("desiredColorSpace", get_desiredColorSpace, null);
        L.RegVar("activeColorSpace", get_activeColorSpace, null);
        L.EndStaticLibs();
    }

    // RVA: 0x23A7FF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IncreaseLevel(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
                QualitySettings.IncreaseLevel(LuaDLL.luaL_checkboolean(L, 1));
            else if (count == 0)
                QualitySettings.IncreaseLevel();
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.QualitySettings.IncreaseLevel");
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A81B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DecreaseLevel(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
                QualitySettings.DecreaseLevel(LuaDLL.luaL_checkboolean(L, 1));
            else if (count == 0)
                QualitySettings.DecreaseLevel();
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.QualitySettings.DecreaseLevel");
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetQualityLevel(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
                QualitySettings.SetQualityLevel((int)LuaDLL.luaL_checknumber(L, 1), LuaDLL.luaL_checkboolean(L, 2));
            else if (count == 1)
                QualitySettings.SetQualityLevel((int)LuaDLL.luaL_checknumber(L, 1));
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.QualitySettings.SetQualityLevel");
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRenderPipelineAssetAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ToLua.Push(L, QualitySettings.GetRenderPipelineAssetAt((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetQualityLevel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, QualitySettings.GetQualityLevel());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A886C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var a = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var b = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8AB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelLightCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.pixelLightCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8BE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadows(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.shadows);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8D28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowProjection(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.shadowProjection);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8E70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowCascades(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.shadowCascades);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A8FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowDistance(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, QualitySettings.shadowDistance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A90DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowResolution(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.shadowResolution);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A9224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowmaskMode(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.shadowmaskMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A936C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowNearPlaneOffset(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, QualitySettings.shadowNearPlaneOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A94A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowCascade2Split(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, QualitySettings.shadowCascade2Split);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A95E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shadowCascade4Split(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.shadowCascade4Split);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A973C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lodBias(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, QualitySettings.lodBias);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A9878
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_anisotropicFiltering(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.anisotropicFiltering);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A99C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_masterTextureLimit(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.masterTextureLimit);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A9AF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maximumLODLevel(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.maximumLODLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A9C20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_particleRaycastBudget(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.particleRaycastBudget);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A9D50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_softParticles(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, QualitySettings.softParticles);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A9E80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_softVegetation(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, QualitySettings.softVegetation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23A9FB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_vSyncCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.vSyncCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA0E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_antiAliasing(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.antiAliasing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_asyncUploadTimeSlice(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.asyncUploadTimeSlice);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA340
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_asyncUploadBufferSize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.asyncUploadBufferSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA470
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_asyncUploadPersistentBuffer(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, QualitySettings.asyncUploadPersistentBuffer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA5A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_realtimeReflectionProbes(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, QualitySettings.realtimeReflectionProbes);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA6D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_billboardsFaceCameraPosition(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, QualitySettings.billboardsFaceCameraPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_resolutionScalingFixedDPIFactor(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, QualitySettings.resolutionScalingFixedDPIFactor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AA93C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderPipeline(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.renderPipeline);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AAA6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_skinWeights(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.skinWeights);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AABB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingMipmapsActive(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, QualitySettings.streamingMipmapsActive);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AACE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingMipmapsMemoryBudget(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, QualitySettings.streamingMipmapsMemoryBudget);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AAE20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingMipmapsAddAllCameras(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, QualitySettings.streamingMipmapsAddAllCameras);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AAF50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_streamingMipmapsMaxFileIORequests(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.streamingMipmapsMaxFileIORequests);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxQueuedFrames(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, QualitySettings.maxQueuedFrames);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB1B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_names(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.names);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB2E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_desiredColorSpace(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.desiredColorSpace);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_activeColorSpace(IntPtr L)
    {
        try
        {
            ToLua.Push(L, QualitySettings.activeColorSpace);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB570
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pixelLightCount(IntPtr L)
    {
        try
        {
            QualitySettings.pixelLightCount = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB6A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadows(IntPtr L)
    {
        try
        {
            QualitySettings.shadows = (UnityEngine.ShadowQuality)ToLua.CheckObject(L, 2, typeof(UnityEngine.ShadowQuality));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB84C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowProjection(IntPtr L)
    {
        try
        {
            QualitySettings.shadowProjection = (UnityEngine.ShadowProjection)ToLua.CheckObject(L, 2, typeof(UnityEngine.ShadowProjection));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AB9F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowCascades(IntPtr L)
    {
        try
        {
            QualitySettings.shadowCascades = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ABB28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowDistance(IntPtr L)
    {
        try
        {
            QualitySettings.shadowDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ABC5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowResolution(IntPtr L)
    {
        try
        {
            QualitySettings.shadowResolution = (UnityEngine.ShadowResolution)ToLua.CheckObject(L, 2, typeof(UnityEngine.ShadowResolution));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ABE04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowmaskMode(IntPtr L)
    {
        try
        {
            QualitySettings.shadowmaskMode = (UnityEngine.ShadowmaskMode)ToLua.CheckObject(L, 2, typeof(UnityEngine.ShadowmaskMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ABFAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowNearPlaneOffset(IntPtr L)
    {
        try
        {
            QualitySettings.shadowNearPlaneOffset = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC0E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowCascade2Split(IntPtr L)
    {
        try
        {
            QualitySettings.shadowCascade2Split = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_shadowCascade4Split(IntPtr L)
    {
        try
        {
            QualitySettings.shadowCascade4Split = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_lodBias(IntPtr L)
    {
        try
        {
            QualitySettings.lodBias = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC478
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_anisotropicFiltering(IntPtr L)
    {
        try
        {
            QualitySettings.anisotropicFiltering = (UnityEngine.AnisotropicFiltering)ToLua.CheckObject(L, 2, typeof(UnityEngine.AnisotropicFiltering));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_masterTextureLimit(IntPtr L)
    {
        try
        {
            QualitySettings.masterTextureLimit = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maximumLODLevel(IntPtr L)
    {
        try
        {
            QualitySettings.maximumLODLevel = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_particleRaycastBudget(IntPtr L)
    {
        try
        {
            QualitySettings.particleRaycastBudget = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AC9BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_softParticles(IntPtr L)
    {
        try
        {
            QualitySettings.softParticles = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ACAF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_softVegetation(IntPtr L)
    {
        try
        {
            QualitySettings.softVegetation = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ACC24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_vSyncCount(IntPtr L)
    {
        try
        {
            QualitySettings.vSyncCount = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ACD58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_antiAliasing(IntPtr L)
    {
        try
        {
            QualitySettings.antiAliasing = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ACE8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_asyncUploadTimeSlice(IntPtr L)
    {
        try
        {
            QualitySettings.asyncUploadTimeSlice = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ACFC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_asyncUploadBufferSize(IntPtr L)
    {
        try
        {
            QualitySettings.asyncUploadBufferSize = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AD0F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_asyncUploadPersistentBuffer(IntPtr L)
    {
        try
        {
            QualitySettings.asyncUploadPersistentBuffer = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AD228
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_realtimeReflectionProbes(IntPtr L)
    {
        try
        {
            QualitySettings.realtimeReflectionProbes = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AD35C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_billboardsFaceCameraPosition(IntPtr L)
    {
        try
        {
            QualitySettings.billboardsFaceCameraPosition = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AD490
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_resolutionScalingFixedDPIFactor(IntPtr L)
    {
        try
        {
            QualitySettings.resolutionScalingFixedDPIFactor = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AD5C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderPipeline(IntPtr L)
    {
        try
        {
            QualitySettings.renderPipeline = (RenderPipelineAsset)ToLua.CheckObject<RenderPipelineAsset>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AD738
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_skinWeights(IntPtr L)
    {
        try
        {
            QualitySettings.skinWeights = (UnityEngine.SkinWeights)ToLua.CheckObject(L, 2, typeof(UnityEngine.SkinWeights));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AD8E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_streamingMipmapsActive(IntPtr L)
    {
        try
        {
            QualitySettings.streamingMipmapsActive = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ADA14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_streamingMipmapsMemoryBudget(IntPtr L)
    {
        try
        {
            QualitySettings.streamingMipmapsMemoryBudget = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ADB48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_streamingMipmapsAddAllCameras(IntPtr L)
    {
        try
        {
            QualitySettings.streamingMipmapsAddAllCameras = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ADC7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_streamingMipmapsMaxFileIORequests(IntPtr L)
    {
        try
        {
            QualitySettings.streamingMipmapsMaxFileIORequests = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23ADDB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxQueuedFrames(IntPtr L)
    {
        try
        {
            QualitySettings.maxQueuedFrames = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23AEEA8
    public UnityEngine_QualitySettingsWrap() { }
}
