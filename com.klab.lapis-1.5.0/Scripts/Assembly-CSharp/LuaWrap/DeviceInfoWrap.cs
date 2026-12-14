// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1742F20
using System;
using LuaInterface;

public class DeviceInfoWrap
{
    // RVA: 0x174295C
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("DeviceInfo");
        L.RegFunction("GenerateAssetStateLog", GenerateAssetStateLog);
        L.RegVar("UnsupportedIdentifier", get_UnsupportedIdentifier, null);
        L.RegVar("OS", get_OS, null);
        L.RegVar("ProcessorType", get_ProcessorType, null);
        L.RegVar("SystemMemorySize", get_SystemMemorySize, null);
        L.RegVar("DeviceName", get_DeviceName, null);
        L.RegVar("Device", get_Device, null);
        L.RegVar("GraphicsMemorySize", get_GraphicsMemorySize, null);
        L.RegVar("GraphicsDeviceName", get_GraphicsDeviceName, null);
        L.RegVar("GraphicsDeviceVendor", get_GraphicsDeviceVendor, null);
        L.RegVar("GraphicsDeviceId", get_GraphicsDeviceId, null);
        L.RegVar("GraphicsDeviceVendorId", get_GraphicsDeviceVendorId, null);
        L.RegVar("Supports2DArrayTextures", get_Supports2DArrayTextures, null);
        L.RegVar("SupportsInstancing", get_SupportsInstancing, null);
        L.RegVar("SupportsRenderTextureFormatHdr", get_SupportsRenderTextureFormatHdr, null);
        L.RegVar("SupportsRenderTextureFormatRGB111110Float", get_SupportsRenderTextureFormatRGB111110Float, null);
        L.RegVar("SupportsTextureFormatAstc", get_SupportsTextureFormatAstc, null);
        L.RegVar("MaxCubemapSize", get_MaxCubemapSize, null);
        L.RegVar("Storage", get_Storage, null);
        L.RegVar("Timezone", get_Timezone, null);
        L.EndStaticLibs();
    }

    // RVA: 0x1741120
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GenerateAssetStateLog(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            LuaDLL.lua_pushstring(L, DeviceInfo.GenerateAssetStateLog(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174129C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UnsupportedIdentifier(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.UnsupportedIdentifier);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17413F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OS(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.OS);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741520
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ProcessorType(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.ProcessorType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741650
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SystemMemorySize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, DeviceInfo.SystemMemorySize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DeviceName(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.DeviceName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17418B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Device(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.Device);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17419E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GraphicsMemorySize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, DeviceInfo.GraphicsMemorySize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741B10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GraphicsDeviceName(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.GraphicsDeviceName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741C40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GraphicsDeviceVendor(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.GraphicsDeviceVendor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741D70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GraphicsDeviceId(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, DeviceInfo.GraphicsDeviceId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741EA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_GraphicsDeviceVendorId(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, DeviceInfo.GraphicsDeviceVendorId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1741FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Supports2DArrayTextures(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DeviceInfo.Supports2DArrayTextures);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1742100
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SupportsInstancing(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DeviceInfo.SupportsInstancing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1742230
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SupportsRenderTextureFormatHdr(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DeviceInfo.SupportsRenderTextureFormatHdr);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1742364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SupportsRenderTextureFormatRGB111110Float(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DeviceInfo.SupportsRenderTextureFormatRGB111110Float);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1742498
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SupportsTextureFormatAstc(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, DeviceInfo.SupportsTextureFormatAstc);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17425CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaxCubemapSize(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, DeviceInfo.MaxCubemapSize);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17426FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Storage(IntPtr L)
    {
        try
        {
            LuaDLL.tolua_pushint64(L, DeviceInfo.Storage);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x174282C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Timezone(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushstring(L, DeviceInfo.Timezone);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
