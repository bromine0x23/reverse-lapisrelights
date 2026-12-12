// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkChannelConfig（Wwise SWIG 设置包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式逐项还原）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkChannelConfig : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    internal AkChannelConfig(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    internal static IntPtr getCPtr(AkChannelConfig obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    ~AkChannelConfig()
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
                    AkSoundEnginePINVOKE.CSharp_delete_AkChannelConfig(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    public AkChannelConfig()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkChannelConfig__SWIG_0();
        swigCMemOwn = true;
    }

    public AkChannelConfig(uint in_uNumChannels, uint in_uChannelMask)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkChannelConfig__SWIG_1(in_uNumChannels, in_uChannelMask);
        swigCMemOwn = true;
    }

    public uint uNumChannels
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkChannelConfig_uNumChannels_get(swigCPtr); }
        set { AkSoundEnginePINVOKE.CSharp_AkChannelConfig_uNumChannels_set(swigCPtr, value); }
    }

    public uint eConfigType
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkChannelConfig_eConfigType_get(swigCPtr); }
        set { AkSoundEnginePINVOKE.CSharp_AkChannelConfig_eConfigType_set(swigCPtr, value); }
    }

    public uint uChannelMask
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkChannelConfig_uChannelMask_get(swigCPtr); }
        set { AkSoundEnginePINVOKE.CSharp_AkChannelConfig_uChannelMask_set(swigCPtr, value); }
    }

    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkChannelConfig_Clear(swigCPtr);
    }

    public void SetStandard(uint in_uChannelMask)
    {
        AkSoundEnginePINVOKE.CSharp_AkChannelConfig_SetStandard(swigCPtr, in_uChannelMask);
    }

    public void SetStandardOrAnonymous(uint in_uNumChannels, uint in_uChannelMask)
    {
        AkSoundEnginePINVOKE.CSharp_AkChannelConfig_SetStandardOrAnonymous(swigCPtr, in_uNumChannels, in_uChannelMask);
    }

    public void SetAnonymous(uint in_uNumChannels)
    {
        AkSoundEnginePINVOKE.CSharp_AkChannelConfig_SetAnonymous(swigCPtr, in_uNumChannels);
    }

    public void SetAmbisonic(uint in_uNumChannels)
    {
        AkSoundEnginePINVOKE.CSharp_AkChannelConfig_SetAmbisonic(swigCPtr, in_uNumChannels);
    }

    public bool IsValid()
    {
        return AkSoundEnginePINVOKE.CSharp_AkChannelConfig_IsValid(swigCPtr);
    }

    public uint Serialize()
    {
        return AkSoundEnginePINVOKE.CSharp_AkChannelConfig_Serialize(swigCPtr);
    }

    public void Deserialize(uint in_uChannelConfig)
    {
        AkSoundEnginePINVOKE.CSharp_AkChannelConfig_Deserialize(swigCPtr, in_uChannelConfig);
    }

    public AkChannelConfig RemoveLFE()
    {
        IntPtr p = AkSoundEnginePINVOKE.CSharp_AkChannelConfig_RemoveLFE(swigCPtr);
        return p == IntPtr.Zero ? null : new AkChannelConfig(p, false);
    }

    public AkChannelConfig RemoveCenter()
    {
        IntPtr p = AkSoundEnginePINVOKE.CSharp_AkChannelConfig_RemoveCenter(swigCPtr);
        return p == IntPtr.Zero ? null : new AkChannelConfig(p, false);
    }

    public bool IsChannelConfigSupported()
    {
        return AkSoundEnginePINVOKE.CSharp_AkChannelConfig_IsChannelConfigSupported(swigCPtr);
    }
}
