using UnityEngine;

public class GDeviceU3DInterface
{
    private static AndroidJavaClass cls_Device;
    private static string m_strCheckResult;
    private static string m_strDeviceName;
    private static string m_strDeviceModel;
    private static long m_lDeviceDisk;
    private static long m_lDeviceMemory;
    private static string m_strDeviceOs;
    private static string m_strGpuInfo;
    private static int m_strScreenSizeOffset;
    private static string m_strAllScreenInfo;
    private static string m_strOpenGLVersion;
    private static string m_strCPUName;
    private static string m_strCpuSpeed;
    private static string m_strCPUCount;
    private static string m_strAllCpuSpeed;
    private static bool m_bIsInit;
    private static string m_strGpuSpeed;
    private static string m_strProviderName;
    private static string m_strAPNType;
    private static string m_strWidthPixels;
    private static string m_strHeightPixels;
    private static string m_strLocalHostIp;
    private static string m_strMacAddress;
    private static int m_nDpi;

    // RVA: 0x1A373C4
    public static void Init()
    {
        if (m_bIsInit) return;
        cls_Device.CallStatic("setDeviceGpuInfo", SystemInfo.graphicsDeviceName);
        var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        var context = activity.Call<AndroidJavaObject>("getApplicationContext");
        cls_Device.CallStatic("init", context);
        m_bIsInit = true;
    }

    // RVA: 0x1A37664
    public static void SetGradePriority(string strFirstJudgement)
    {
        cls_Device.CallStatic("setGradePriority", strFirstJudgement);
    }

    // RVA: 0x1A37750
    public static void SetProjectID(string strProjectID)
    {
        cls_Device.CallStatic("setProjectID", strProjectID);
    }

    // RVA: 0x1A3783C
    public static string GetOpenGLVersion()
    {
        m_strOpenGLVersion = cls_Device.CallStatic<string>("getOpenGLVersion");
        return m_strOpenGLVersion;
    }

    // RVA: 0x1A37974
    public static string GetDeviceLevelResult()
    {
        m_strCheckResult = cls_Device.CallStatic<string>("getDeviceLevelResult");
        return m_strCheckResult;
    }

    // RVA: 0x1A37AAC
    public static string GetDeviceName()
    {
        m_strDeviceName = cls_Device.CallStatic<string>("getDeviceName");
        return m_strDeviceName;
    }

    // RVA: 0x1A37BE4
    public static string GetDeviceModel()
    {
        m_strDeviceModel = cls_Device.CallStatic<string>("getDeviceModel");
        return m_strDeviceModel;
    }

    // RVA: 0x1A37D1C
    public static long GetDeviceDisk()
    {
        m_lDeviceDisk = cls_Device.CallStatic<long>("getDeviceDisk");
        return m_lDeviceDisk;
    }

    // RVA: 0x1A37E54
    public static long GetDeviceMemory()
    {
        m_lDeviceMemory = cls_Device.CallStatic<long>("getDeviceMemory");
        return m_lDeviceMemory;
    }

    // RVA: 0x1A37F8C
    public static string GetDeviceOs()
    {
        m_strDeviceOs = cls_Device.CallStatic<string>("getDeviceOs");
        return m_strDeviceOs;
    }

    // RVA: 0x1A380C4
    public static int GetScreenSizeOffset()
    {
        m_strScreenSizeOffset = cls_Device.CallStatic<int>("getScreenSizeOffset");
        return m_strScreenSizeOffset;
    }

    // RVA: 0x1A381FC
    public static string GetAllScreenInfo()
    {
        m_strAllScreenInfo = cls_Device.CallStatic<string>("getAllScreenInfo");
        return m_strAllScreenInfo;
    }

    // RVA: 0x1A38334
    public static string GetDeviceGpu()
    {
        m_strGpuInfo = SystemInfo.graphicsDeviceName;
        return m_strGpuInfo;
    }

    // RVA: 0x1A383B4
    public static string GetCPUName()
    {
        m_strCPUName = cls_Device.CallStatic<string>("getCPUName");
        return m_strCPUName;
    }

    // RVA: 0x1A384EC
    public static string GetCPUSpeed()
    {
        m_strCpuSpeed = cls_Device.CallStatic<string>("getCPUSpeed");
        return m_strCpuSpeed;
    }

    // RVA: 0x1A38624
    public static string GetCPUCount()
    {
        m_strCPUCount = cls_Device.CallStatic<string>("getCPUCount");
        return m_strCPUCount;
    }

    // RVA: 0x1A3875C
    public static string GetAllCPUSpeed()
    {
        m_strAllCpuSpeed = cls_Device.CallStatic<string>("getAllCPUSpeed");
        return m_strAllCpuSpeed;
    }

    // RVA: 0x1A38894
    public static string GetGPUSpeed()
    {
        m_strGpuSpeed = cls_Device.CallStatic<string>("getGpuClockSpeed");
        return m_strGpuSpeed;
    }

    // RVA: 0x1A389CC
    public static string GetProvidersName()
    {
        m_strProviderName = cls_Device.CallStatic<string>("getProvidersName");
        return m_strProviderName;
    }

    // RVA: 0x1A38B04
    public static string GetAPNType()
    {
        m_strAPNType = cls_Device.CallStatic<string>("getAPNType");
        return m_strAPNType;
    }

    // RVA: 0x1A38C3C
    public static string GetWidthPixels()
    {
        m_strWidthPixels = cls_Device.CallStatic<string>("getWidthPixels");
        return m_strWidthPixels;
    }

    // RVA: 0x1A38D74
    public static string GetHeightPixels()
    {
        m_strHeightPixels = cls_Device.CallStatic<string>("getHeightPixels");
        return m_strHeightPixels;
    }

    // RVA: 0x1A38EAC
    public static int GetDpi()
    {
        m_nDpi = cls_Device.CallStatic<int>("getDpi");
        return m_nDpi;
    }

    // RVA: 0x1A38FE4
    public static string GetLocalHostIp()
    {
        m_strLocalHostIp = cls_Device.CallStatic<string>("getLocalHostIp");
        return m_strLocalHostIp;
    }

    // RVA: 0x1A3911C
    public static string GetMacAddress()
    {
        m_strMacAddress = cls_Device.CallStatic<string>("getMacAddress");
        return m_strMacAddress;
    }

    // RVA: 0x1A39254
    public GDeviceU3DInterface() { }

    // RVA: 0x1A3925C
    static GDeviceU3DInterface()
    {
        cls_Device = new AndroidJavaClass("com.gbase.gdevice.GDeviceInterface");
    }
}
