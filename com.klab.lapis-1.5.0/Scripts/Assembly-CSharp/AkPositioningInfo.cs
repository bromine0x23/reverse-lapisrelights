// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkPositioningInfo（Wwise SWIG 定位参数包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkPositioningInfo : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x1599744
    internal AkPositioningInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1599784
    internal static IntPtr getCPtr(AkPositioningInfo obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x15997D4
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1599808
    ~AkPositioningInfo()
    {
        Dispose();
    }

    // RVA: 0x1599878
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkPositioningInfo(swigCPtr);   // 0x1599910
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x15999A4
    public float fCenterPct
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fCenterPct_set(swigCPtr, value); }   // 0x1599A20
        // RVA: 0x1599A20
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fCenterPct_get(swigCPtr); }
    }

    // RVA: 0x1599A8C
    public AkSpeakerPanningType pannerType
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_pannerType_set(swigCPtr, (int)value); }   // 0x1599B08
        // RVA: 0x1599B08
        get { return (AkSpeakerPanningType)AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_pannerType_get(swigCPtr); }
    }

    // RVA: 0x1599B74
    public Ak3DPositionType e3dPositioningType
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_e3dPositioningType_set(swigCPtr, (int)value); }   // 0x1599BF0
        // RVA: 0x1599BF0
        get { return (Ak3DPositionType)AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_e3dPositioningType_get(swigCPtr); }
    }

    // RVA: 0x1599C5C
    public bool bHoldEmitterPosAndOrient
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_bHoldEmitterPosAndOrient_set(swigCPtr, value); }   // 0x1599CD8
        // RVA: 0x1599CD8
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_bHoldEmitterPosAndOrient_get(swigCPtr); }
    }

    // RVA: 0x1599D44
    public Ak3DSpatializationMode e3DSpatializationMode
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_e3DSpatializationMode_set(swigCPtr, (int)value); }   // 0x1599DC0
        // RVA: 0x1599DC0
        get { return (Ak3DSpatializationMode)AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_e3DSpatializationMode_get(swigCPtr); }
    }

    // RVA: 0x1599E2C
    public bool bEnableAttenuation
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_bEnableAttenuation_set(swigCPtr, value); }   // 0x1599EA8
        // RVA: 0x1599EA8
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_bEnableAttenuation_get(swigCPtr); }
    }

    // RVA: 0x1599F14
    public bool bUseConeAttenuation
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_bUseConeAttenuation_set(swigCPtr, value); }   // 0x1599F90
        // RVA: 0x1599F90
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_bUseConeAttenuation_get(swigCPtr); }
    }

    // RVA: 0x1599FFC
    public float fInnerAngle
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fInnerAngle_set(swigCPtr, value); }   // 0x159A078
        // RVA: 0x159A078
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fInnerAngle_get(swigCPtr); }
    }

    // RVA: 0x159A0E4
    public float fOuterAngle
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fOuterAngle_set(swigCPtr, value); }   // 0x159A160
        // RVA: 0x159A160
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fOuterAngle_get(swigCPtr); }
    }

    // RVA: 0x159A1CC
    public float fConeMaxAttenuation
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fConeMaxAttenuation_set(swigCPtr, value); }   // 0x159A248
        // RVA: 0x159A248
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fConeMaxAttenuation_get(swigCPtr); }
    }

    // RVA: 0x159A2B4
    public float LPFCone
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_LPFCone_set(swigCPtr, value); }   // 0x159A330
        // RVA: 0x159A330
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_LPFCone_get(swigCPtr); }
    }

    // RVA: 0x159A39C
    public float HPFCone
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_HPFCone_set(swigCPtr, value); }   // 0x159A418
        // RVA: 0x159A418
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_HPFCone_get(swigCPtr); }
    }

    // RVA: 0x159A484
    public float fMaxDistance
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fMaxDistance_set(swigCPtr, value); }   // 0x159A500
        // RVA: 0x159A500
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fMaxDistance_get(swigCPtr); }
    }

    // RVA: 0x159A56C
    public float fVolDryAtMaxDist
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fVolDryAtMaxDist_set(swigCPtr, value); }   // 0x159A5E8
        // RVA: 0x159A5E8
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fVolDryAtMaxDist_get(swigCPtr); }
    }

    // RVA: 0x159A654
    public float fVolAuxGameDefAtMaxDist
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_set(swigCPtr, value); }   // 0x159A6D0
        // RVA: 0x159A6D0
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_get(swigCPtr); }
    }

    // RVA: 0x159A73C
    public float fVolAuxUserDefAtMaxDist
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_set(swigCPtr, value); }   // 0x159A7B8
        // RVA: 0x159A7B8
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_get(swigCPtr); }
    }

    // RVA: 0x159A824
    public float LPFValueAtMaxDist
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_LPFValueAtMaxDist_set(swigCPtr, value); }   // 0x159A8A0
        // RVA: 0x159A8A0
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_LPFValueAtMaxDist_get(swigCPtr); }
    }

    // RVA: 0x159A90C
    public float HPFValueAtMaxDist
    {
        set { AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_HPFValueAtMaxDist_set(swigCPtr, value); }   // 0x159A988
        // RVA: 0x159A988
        get { return AkSoundEnginePINVOKE.CSharp_AkPositioningInfo_HPFValueAtMaxDist_get(swigCPtr); }
    }

    // RVA: 0x159A9F4
    public AkPositioningInfo()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkPositioningInfo();   // 0x159AA48
        swigCMemOwn = true;
    }
}
