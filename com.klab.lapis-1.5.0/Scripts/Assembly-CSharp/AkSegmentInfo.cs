// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSegmentInfo（Wwise SWIG 音乐段落信息包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkSegmentInfo : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x15A19FC
    internal AkSegmentInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x15A1A3C
    internal static IntPtr getCPtr(AkSegmentInfo obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x15A1A8C
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x15A1AC0
    ~AkSegmentInfo()
    {
        Dispose();
    }

    // RVA: 0x15A1B30
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkSegmentInfo(swigCPtr);   // 0x15A1BC8
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x15A1C5C
    public int iCurrentPosition
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iCurrentPosition_set(swigCPtr, value); }   // 0x15A1CD8
        // RVA: 0x15A1CD8
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iCurrentPosition_get(swigCPtr); }
    }

    // RVA: 0x15A1D44
    public int iPreEntryDuration
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iPreEntryDuration_set(swigCPtr, value); }   // 0x15A1DC0
        // RVA: 0x15A1DC0
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iPreEntryDuration_get(swigCPtr); }
    }

    // RVA: 0x15A1E2C
    public int iActiveDuration
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iActiveDuration_set(swigCPtr, value); }   // 0x15A1EA8
        // RVA: 0x15A1EA8
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iActiveDuration_get(swigCPtr); }
    }

    // RVA: 0x15A1F14
    public int iPostExitDuration
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iPostExitDuration_set(swigCPtr, value); }   // 0x15A1F90
        // RVA: 0x15A1F90
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iPostExitDuration_get(swigCPtr); }
    }

    // RVA: 0x15A1FFC
    public int iRemainingLookAheadTime
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iRemainingLookAheadTime_set(swigCPtr, value); }   // 0x15A2078
        // RVA: 0x15A2078
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_iRemainingLookAheadTime_get(swigCPtr); }
    }

    // RVA: 0x15A20E4
    public float fBeatDuration
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fBeatDuration_set(swigCPtr, value); }   // 0x15A2160
        // RVA: 0x15A2160
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fBeatDuration_get(swigCPtr); }
    }

    // RVA: 0x15A21CC
    public float fBarDuration
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fBarDuration_set(swigCPtr, value); }   // 0x15A2248
        // RVA: 0x15A2248
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fBarDuration_get(swigCPtr); }
    }

    // RVA: 0x15A22B4
    public float fGridDuration
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fGridDuration_set(swigCPtr, value); }   // 0x15A2330
        // RVA: 0x15A2330
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fGridDuration_get(swigCPtr); }
    }

    // RVA: 0x15A239C
    public float fGridOffset
    {
        set { AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fGridOffset_set(swigCPtr, value); }   // 0x15A2418
        // RVA: 0x15A2418
        get { return AkSoundEnginePINVOKE.CSharp_AkSegmentInfo_fGridOffset_get(swigCPtr); }
    }

    // RVA: 0x15A2484
    public AkSegmentInfo()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkSegmentInfo();   // 0x15A24D8
        swigCMemOwn = true;
    }
}
