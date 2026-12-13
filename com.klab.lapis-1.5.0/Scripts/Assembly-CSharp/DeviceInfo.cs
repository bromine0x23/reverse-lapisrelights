// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DeviceInfo
//  来源：dump_model.json + IDA ARM64（smallbatch15.json）
// =============================================================================

using UnityEngine;

public static class DeviceInfo
{
    // RVA: 0x1741034
    public static string UnsupportedIdentifier
    {
        get { return "n/a"; }
    }

    // RVA: 0x174107C
    public static string OS
    {
        get { return SystemInfo.operatingSystem; }
    }

    // RVA: 0x1741084
    public static string ProcessorType
    {
        get { return SystemInfo.processorType; }
    }

    // RVA: 0x174108C
    public static int SystemMemorySize
    {
        get { return SystemInfo.systemMemorySize; }
    }

    // RVA: 0x1741094
    public static string DeviceName
    {
        get { return SystemInfo.deviceName; }
    }

    // RVA: 0x174109C
    public static string Device
    {
        get { return SystemInfo.deviceModel; }
    }

    // RVA: 0x17410A4
    public static int GraphicsMemorySize
    {
        get { return SystemInfo.graphicsMemorySize; }
    }

    // RVA: 0x17410AC
    public static string GraphicsDeviceName
    {
        get { return SystemInfo.graphicsDeviceName; }
    }

    // RVA: 0x17410B4
    public static string GraphicsDeviceVendor
    {
        get { return SystemInfo.graphicsDeviceVendor; }
    }

    // RVA: 0x17410BC
    public static int GraphicsDeviceId
    {
        get { return SystemInfo.graphicsDeviceID; }
    }

    // RVA: 0x17410C4
    public static int GraphicsDeviceVendorId
    {
        get { return SystemInfo.graphicsDeviceVendorID; }
    }

    // RVA: 0x17410CC
    public static bool Supports2DArrayTextures
    {
        get { return SystemInfo.supports2DArrayTextures; }
    }

    // RVA: 0x17410D4
    public static bool SupportsInstancing
    {
        get { return SystemInfo.supportsInstancing; }
    }

    // RVA: 0x17410DC
    public static bool SupportsRenderTextureFormatHdr
    {
        get { return SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)9); }
    }

    // RVA: 0x17410E8
    public static bool SupportsRenderTextureFormatRGB111110Float
    {
        get { return SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)0x16); }
    }

    // RVA: 0x17410F4
    public static bool SupportsTextureFormatAstc
    {
        get { return SystemInfo.SupportsTextureFormat((TextureFormat)0x32); }
    }

    // RVA: 0x1741100
    public static int MaxCubemapSize
    {
        get { return SystemInfo.maxCubemapSize; }
    }

    // RVA: 0x1741108
    public static long Storage
    {
        get { return Jackpot.Platform.GetDiskFreeSpace(); }
    }

    // RVA: 0x1741110
    public static string Timezone
    {
        get { return Jackpot.Platform.GetDeviceTimeZone(); }
    }

    // RVA: 0x1741118
    public static string GenerateAssetStateLog(string seed)
    {
        return Jackpot.Platform.GenerateAssetStateLog(seed);
    }
}
