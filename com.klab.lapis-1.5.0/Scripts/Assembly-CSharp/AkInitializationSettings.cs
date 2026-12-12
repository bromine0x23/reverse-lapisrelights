// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkInitializationSettings（Wwise SWIG 设置包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式逐项还原）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkInitializationSettings : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    internal AkInitializationSettings(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    internal static IntPtr getCPtr(AkInitializationSettings obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    ~AkInitializationSettings()
    {
        Dispose();
    }

    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkInitializationSettings(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    public AkInitializationSettings()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkInitializationSettings();
        swigCMemOwn = true;
    }

    public AkStreamMgrSettings streamMgrSettings
    {
        get
        {
            IntPtr p = AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_streamMgrSettings_get(swigCPtr);
            return p == IntPtr.Zero ? null : new AkStreamMgrSettings(p, false);
        }
        set { AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_streamMgrSettings_set(swigCPtr, AkStreamMgrSettings.getCPtr(value)); }
    }

    public AkDeviceSettings deviceSettings
    {
        get
        {
            IntPtr p = AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_deviceSettings_get(swigCPtr);
            return p == IntPtr.Zero ? null : new AkDeviceSettings(p, false);
        }
        set { AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_deviceSettings_set(swigCPtr, AkDeviceSettings.getCPtr(value)); }
    }

    public AkInitSettings initSettings
    {
        get
        {
            IntPtr p = AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_initSettings_get(swigCPtr);
            return p == IntPtr.Zero ? null : new AkInitSettings(p, false);
        }
        set { AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_initSettings_set(swigCPtr, AkInitSettings.getCPtr(value)); }
    }

    public AkPlatformInitSettings platformSettings
    {
        get
        {
            IntPtr p = AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_platformSettings_get(swigCPtr);
            return p == IntPtr.Zero ? null : new AkPlatformInitSettings(p, false);
        }
        set { AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_platformSettings_set(swigCPtr, AkPlatformInitSettings.getCPtr(value)); }
    }

    public AkMusicSettings musicSettings
    {
        get
        {
            IntPtr p = AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_musicSettings_get(swigCPtr);
            return p == IntPtr.Zero ? null : new AkMusicSettings(p, false);
        }
        set { AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_musicSettings_set(swigCPtr, AkMusicSettings.getCPtr(value)); }
    }

    public AkUnityPlatformSpecificSettings unityPlatformSpecificSettings
    {
        get
        {
            IntPtr p = AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_unityPlatformSpecificSettings_get(swigCPtr);
            return p == IntPtr.Zero ? null : new AkUnityPlatformSpecificSettings(p, false);
        }
        set { AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_unityPlatformSpecificSettings_set(swigCPtr, AkUnityPlatformSpecificSettings.getCPtr(value)); }
    }

    public bool useAsyncOpen
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_useAsyncOpen_get(swigCPtr); }
        set { AkSoundEnginePINVOKE.CSharp_AkInitializationSettings_useAsyncOpen_set(swigCPtr, value); }
    }
}
