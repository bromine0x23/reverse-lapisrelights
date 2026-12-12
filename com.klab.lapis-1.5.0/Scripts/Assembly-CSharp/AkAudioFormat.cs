// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAudioFormat（Wwise 音频格式 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkAudioFormat : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x163D554
    internal AkAudioFormat(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x163D594
    internal static IntPtr getCPtr(AkAudioFormat obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x163D5E4
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x163D618（析构函数 → Finalize）
    ~AkAudioFormat()
    {
        Dispose();
    }

    // RVA: 0x163D688
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkAudioFormat(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x163D7B4
    public uint uSampleRate
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uSampleRate_set(swigCPtr, value); }
        // RVA: 0x163D830
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uSampleRate_get(swigCPtr); }
    }

    // RVA: 0x163D89C
    public AkChannelConfig channelConfig
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioFormat_channelConfig_set(swigCPtr, AkChannelConfig.getCPtr(value)); }
        // RVA: 0x163D92C
        get
        {
            IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkAudioFormat_channelConfig_get(swigCPtr);   // 0x163D98C

            // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x163D99C）。
            return cPtr == IntPtr.Zero ? null : new AkChannelConfig(cPtr, false);
        }
    }

    // RVA: 0x163D9DC
    public uint uBitsPerSample
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uBitsPerSample_set(swigCPtr, value); }
        // RVA: 0x163DA58
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uBitsPerSample_get(swigCPtr); }
    }

    // RVA: 0x163DAC4
    public uint uBlockAlign
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uBlockAlign_set(swigCPtr, value); }
        // RVA: 0x163DB40
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uBlockAlign_get(swigCPtr); }
    }

    // RVA: 0x163DBAC
    public uint uTypeID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uTypeID_set(swigCPtr, value); }
        // RVA: 0x163DC28
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uTypeID_get(swigCPtr); }
    }

    // RVA: 0x163DC94
    public uint uInterleaveID
    {
        set { AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uInterleaveID_set(swigCPtr, value); }
        // RVA: 0x163DD10
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_uInterleaveID_get(swigCPtr); }
    }

    // RVA: 0x163DD7C
    public uint GetNumChannels()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_GetNumChannels(swigCPtr);
    }

    // RVA: 0x163DDE8
    public uint GetBitsPerSample()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_GetBitsPerSample(swigCPtr);
    }

    // RVA: 0x163DE54
    public uint GetBlockAlign()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_GetBlockAlign(swigCPtr);
    }

    // RVA: 0x163DEC0
    public uint GetTypeID()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_GetTypeID(swigCPtr);
    }

    // RVA: 0x163DF2C
    public uint GetInterleaveID()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_GetInterleaveID(swigCPtr);
    }

    // RVA: 0x163DF98
    public void SetAll(uint in_uSampleRate, AkChannelConfig in_channelConfig, uint in_uBitsPerSample,
        uint in_uBlockAlign, uint in_uTypeID, uint in_uInterleaveID)
    {
        AkSoundEnginePINVOKE.CSharp_AkAudioFormat_SetAll(swigCPtr, in_uSampleRate,
            AkChannelConfig.getCPtr(in_channelConfig), in_uBitsPerSample, in_uBlockAlign,
            in_uTypeID, in_uInterleaveID);   // 0x163E05C
    }

    // RVA: 0x163E060
    public bool IsChannelConfigSupported()
    {
        return AkSoundEnginePINVOKE.CSharp_AkAudioFormat_IsChannelConfigSupported(swigCPtr);   // 0x163E0C8
    }

    // RVA: 0x163E0CC
    public AkAudioFormat()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkAudioFormat();
        swigCMemOwn = true;
    }
}
