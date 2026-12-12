// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAudioSettings（Wwise SWIG 音频设置包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkAudioSettings : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x1640824
    internal AkAudioSettings(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1640864
    internal static IntPtr getCPtr(AkAudioSettings obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x16408B4
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x16408E8
    ~AkAudioSettings()
    {
        Dispose();
    }

    // RVA: 0x1640958
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkAudioSettings(swigCPtr);   // 0x16409F0
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1640A84
    public uint uNumSamplesPerFrame
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioSettings_uNumSamplesPerFrame_set(swigCPtr, value); }   // 0x1640B00
        // RVA: 0x1640B00
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioSettings_uNumSamplesPerFrame_get(swigCPtr); }
    }

    // RVA: 0x1640B6C
    public uint uNumSamplesPerSecond
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioSettings_uNumSamplesPerSecond_set(swigCPtr, value); }   // 0x1640BE8
        // RVA: 0x1640BE8
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioSettings_uNumSamplesPerSecond_get(swigCPtr); }
    }

    // RVA: 0x1640C54
    public AkAudioSettings()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkAudioSettings();   // 0x1640CA8
        swigCMemOwn = true;
    }
}
