// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkOutputSettings（Wwise SWIG 设置包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式逐项还原）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkOutputSettings : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    internal AkOutputSettings(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    internal static IntPtr getCPtr(AkOutputSettings obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    ~AkOutputSettings()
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
                    AkSoundEnginePINVOKE.CSharp_delete_AkOutputSettings(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    public AkOutputSettings()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkOutputSettings__SWIG_0();
        swigCMemOwn = true;
    }

    public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig, AkPanningRule in_ePanning)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkOutputSettings__SWIG_1(in_szDeviceShareSet, in_idDevice, AkChannelConfig.getCPtr(in_channelConfig), (int)in_ePanning);
        swigCMemOwn = true;
    }

    public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkOutputSettings__SWIG_2(in_szDeviceShareSet, in_idDevice, AkChannelConfig.getCPtr(in_channelConfig));
        swigCMemOwn = true;
    }

    public AkOutputSettings(string in_szDeviceShareSet, uint in_idDevice)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkOutputSettings__SWIG_3(in_szDeviceShareSet, in_idDevice);
        swigCMemOwn = true;
    }

    public AkOutputSettings(string in_szDeviceShareSet)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkOutputSettings__SWIG_4(in_szDeviceShareSet);
        swigCMemOwn = true;
    }

    public uint audioDeviceShareset
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkOutputSettings_audioDeviceShareset_get(swigCPtr); }
        set { AkSoundEnginePINVOKE.CSharp_AkOutputSettings_audioDeviceShareset_set(swigCPtr, value); }
    }

    public uint idDevice
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkOutputSettings_idDevice_get(swigCPtr); }
        set { AkSoundEnginePINVOKE.CSharp_AkOutputSettings_idDevice_set(swigCPtr, value); }
    }

    public AkPanningRule ePanningRule
    {
        get { return (AkPanningRule)AkSoundEnginePINVOKE.CSharp_AkOutputSettings_ePanningRule_get(swigCPtr); }
        set { AkSoundEnginePINVOKE.CSharp_AkOutputSettings_ePanningRule_set(swigCPtr, (int)value); }
    }

    public AkChannelConfig channelConfig
    {
        get
        {
            IntPtr p = AkSoundEnginePINVOKE.CSharp_AkOutputSettings_channelConfig_get(swigCPtr);
            return p == IntPtr.Zero ? null : new AkChannelConfig(p, false);
        }
        set { AkSoundEnginePINVOKE.CSharp_AkOutputSettings_channelConfig_set(swigCPtr, AkChannelConfig.getCPtr(value)); }
    }
}
