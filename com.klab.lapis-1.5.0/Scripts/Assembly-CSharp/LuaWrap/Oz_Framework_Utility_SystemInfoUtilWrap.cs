using System;
using LuaInterface;
using Oz.Framework.Utility;

public class Oz_Framework_Utility_SystemInfoUtilWrap
{
    // RVA: 0x25CA580
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SystemInfoUtil), typeof(object), null);
        L.RegFunction("IsFormatSupported", IsFormatSupported);
        L.RegFunction("SupportsBlendingOnRenderTextureFormat", SupportsBlendingOnRenderTextureFormat);
        L.RegFunction("SupportsRenderTextureFormat", SupportsRenderTextureFormat);
        L.RegFunction("SupportsTextureFormat", SupportsTextureFormat);
        L.RegFunction("GDeviceU3DInterfaceInit", GDeviceU3DInterfaceInit);
        L.RegFunction("GDeviceU3DInterfaceDeviceLevelResult", GDeviceU3DInterfaceDeviceLevelResult);
        L.RegFunction("New", _CreateOz_Framework_Utility_SystemInfoUtil);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("supportsSparseTextures", get_supportsSparseTextures, null);
        L.RegVar("supports32bitsIndexBuffer", get_supports32bitsIndexBuffer, null);
        L.RegVar("supportsHardwareQuadTopology", get_supportsHardwareQuadTopology, null);
        L.RegVar("supportsInstancing", get_supportsInstancing, null);
        L.RegVar("supportsComputeShaders", get_supportsComputeShaders, null);
        L.RegVar("copyTextureSupport", get_copyTextureSupport, null);
        L.RegVar("supportsCubemapArrayTextures", get_supportsCubemapArrayTextures, null);
        L.RegVar("supports3DRenderTextures", get_supports3DRenderTextures, null);
        L.RegVar("supports2DArrayTextures", get_supports2DArrayTextures, null);
        L.RegVar("supports3DTextures", get_supports3DTextures, null);
        L.RegVar("supportsMotionVectors", get_supportsMotionVectors, null);
        L.RegVar("supportedRenderTargetCount", get_supportedRenderTargetCount, null);
        L.RegVar("supportsSeparatedRenderTargetsBlend", get_supportsSeparatedRenderTargetsBlend, null);
        L.RegVar("supportsMultisampledTextures", get_supportsMultisampledTextures, null);
        L.RegVar("supportsMultisampleAutoResolve", get_supportsMultisampleAutoResolve, null);
        L.RegVar("supportsMipStreaming", get_supportsMipStreaming, null);
        L.RegVar("hasMipMaxLevel", get_hasMipMaxLevel, null);
        L.RegVar("minConstantBufferOffsetAlignment", get_minConstantBufferOffsetAlignment, null);
        L.RegVar("supportsSetConstantBuffer", get_supportsSetConstantBuffer, null);
        L.RegVar("supportsAsyncGPUReadback", get_supportsAsyncGPUReadback, null);
        L.RegVar("supportsRawShadowDepthSampling", get_supportsRawShadowDepthSampling, null);
        L.RegVar("supportsGraphicsFence", get_supportsGraphicsFence, null);
        L.RegVar("maxCubemapSize", get_maxCubemapSize, null);
        L.RegVar("maxTextureSize", get_maxTextureSize, null);
        L.RegVar("npotSupport", get_npotSupport, null);
        L.RegVar("usesReversedZBuffer", get_usesReversedZBuffer, null);
        L.RegVar("supportsTextureWrapMirrorOnce", get_supportsTextureWrapMirrorOnce, null);
        L.RegVar("supportsAsyncCompute", get_supportsAsyncCompute, null);
        L.RegVar("supportsShadows", get_supportsShadows, null);
        L.RegVar("hasDynamicUniformArrayIndexingInFragmentShaders", get_hasDynamicUniformArrayIndexingInFragmentShaders, null);
        L.RegVar("hasHiddenSurfaceRemovalOnGPU", get_hasHiddenSurfaceRemovalOnGPU, null);
        L.RegVar("batteryLevel", get_batteryLevel, null);
        L.RegVar("batteryStatus", get_batteryStatus, null);
        L.RegVar("operatingSystem", get_operatingSystem, null);
        L.RegVar("operatingSystemFamily", get_operatingSystemFamily, null);
        L.RegVar("processorType", get_processorType, null);
        L.RegVar("processorFrequency", get_processorFrequency, null);
        L.RegVar("processorCount", get_processorCount, null);
        L.RegVar("systemMemorySize", get_systemMemorySize, null);
        L.RegVar("deviceUniqueIdentifier", get_deviceUniqueIdentifier, null);
        L.RegVar("deviceName", get_deviceName, null);
        L.RegVar("supportsAccelerometer", get_supportsAccelerometer, null);
        L.RegVar("supportsGyroscope", get_supportsGyroscope, null);
        L.RegVar("deviceModel", get_deviceModel, null);
        L.RegVar("supportsVibration", get_supportsVibration, null);
        L.RegVar("graphicsMultiThreaded", get_graphicsMultiThreaded, null);
        L.RegVar("graphicsShaderLevel", get_graphicsShaderLevel, null);
        L.RegVar("supportsLocationService", get_supportsLocationService, null);
        L.RegVar("graphicsUVStartsAtTop", get_graphicsUVStartsAtTop, null);
        L.RegVar("graphicsDeviceType", get_graphicsDeviceType, null);
        L.RegVar("graphicsDeviceVendorID", get_graphicsDeviceVendorID, null);
        L.RegVar("graphicsDeviceVersion", get_graphicsDeviceVersion, null);
        L.RegVar("graphicsDeviceVendor", get_graphicsDeviceVendor, null);
        L.RegVar("graphicsDeviceName", get_graphicsDeviceName, null);
        L.RegVar("graphicsMemorySize", get_graphicsMemorySize, null);
        L.RegVar("deviceType", get_deviceType, null);
        L.RegVar("supportsAudio", get_supportsAudio, null);
        L.RegVar("graphicsDeviceID", get_graphicsDeviceID, null);
        L.EndClass();
    }

    // RVA: 0x25C5620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_Framework_Utility_SystemInfoUtil(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.Framework.Utility.SystemInfoUtil.New");
            ToLua.PushObject(L, new SystemInfoUtil());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C57D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsFormatSupported(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.IsFormatSupported((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C5980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SupportsBlendingOnRenderTextureFormat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.SupportsBlendingOnRenderTextureFormat((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C5B00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SupportsRenderTextureFormat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.SupportsRenderTextureFormat((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C5C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SupportsTextureFormat(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.SupportsTextureFormat((int)LuaDLL.luaL_checknumber(L, 1)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C5E00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GDeviceU3DInterfaceInit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            SystemInfoUtil.GDeviceU3DInterfaceInit();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C5F2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GDeviceU3DInterfaceDeviceLevelResult(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushstring(L, SystemInfoUtil.GDeviceU3DInterfaceDeviceLevelResult());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsSparseTextures(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsSparseTextures);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C61C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supports32bitsIndexBuffer(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supports32bitsIndexBuffer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C62F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsHardwareQuadTopology(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsHardwareQuadTopology);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6424
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsInstancing(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsInstancing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsComputeShaders(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsComputeShaders);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_copyTextureSupport(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.copyTextureSupport);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C67B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsCubemapArrayTextures(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsCubemapArrayTextures);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C68E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supports3DRenderTextures(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supports3DRenderTextures);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6A14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supports2DArrayTextures(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supports2DArrayTextures);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6B44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supports3DTextures(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supports3DTextures);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6C74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsMotionVectors(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsMotionVectors);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6DA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportedRenderTargetCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.supportedRenderTargetCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C6ED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsSeparatedRenderTargetsBlend(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsSeparatedRenderTargetsBlend);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsMultisampledTextures(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.supportsMultisampledTextures);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7134
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsMultisampleAutoResolve(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsMultisampleAutoResolve);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7264
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsMipStreaming(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsMipStreaming);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7394
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasMipMaxLevel(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.hasMipMaxLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C74C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minConstantBufferOffsetAlignment(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.minConstantBufferOffsetAlignment);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C75F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsSetConstantBuffer(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsSetConstantBuffer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7724
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsAsyncGPUReadback(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsAsyncGPUReadback);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7854
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsRawShadowDepthSampling(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsRawShadowDepthSampling);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7984
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsGraphicsFence(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsGraphicsFence);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7AB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxCubemapSize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.maxCubemapSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7BE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxTextureSize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.maxTextureSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7D14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_npotSupport(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.npotSupport);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7E44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_usesReversedZBuffer(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.usesReversedZBuffer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C7F74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsTextureWrapMirrorOnce(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.supportsTextureWrapMirrorOnce);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C80A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsAsyncCompute(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsAsyncCompute);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C81D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsShadows(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsShadows);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8304
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasDynamicUniformArrayIndexingInFragmentShaders(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.hasDynamicUniformArrayIndexingInFragmentShaders);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasHiddenSurfaceRemovalOnGPU(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.hasHiddenSurfaceRemovalOnGPU);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8564
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_batteryLevel(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, SystemInfoUtil.batteryLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C86A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_batteryStatus(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.batteryStatus);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C87D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_operatingSystem(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.operatingSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_operatingSystemFamily(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.operatingSystemFamily);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8A30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_processorType(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.processorType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8B60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_processorFrequency(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.processorFrequency);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8C90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_processorCount(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.processorCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8DC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_systemMemorySize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.systemMemorySize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C8EF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deviceUniqueIdentifier(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.deviceUniqueIdentifier);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deviceName(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.deviceName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsAccelerometer(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsAccelerometer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9280
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsGyroscope(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsGyroscope);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C93B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deviceModel(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.deviceModel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C94E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsVibration(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsVibration);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsMultiThreaded(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.graphicsMultiThreaded);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9740
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsShaderLevel(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.graphicsShaderLevel);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9870
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsLocationService(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsLocationService);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C99A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsUVStartsAtTop(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.graphicsUVStartsAtTop);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9AD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsDeviceType(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.graphicsDeviceType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9C00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsDeviceVendorID(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.graphicsDeviceVendorID);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9D30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsDeviceVersion(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.graphicsDeviceVersion);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9E60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsDeviceVendor(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.graphicsDeviceVendor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25C9F90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsDeviceName(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, SystemInfoUtil.graphicsDeviceName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25CA0C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsMemorySize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.graphicsMemorySize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25CA1F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deviceType(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.deviceType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25CA320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_supportsAudio(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, SystemInfoUtil.supportsAudio);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25CA450
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_graphicsDeviceID(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, SystemInfoUtil.graphicsDeviceID);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x25CB7B4
    public Oz_Framework_Utility_SystemInfoUtilWrap() { }
}
