// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkImageSourceParams（Wwise SWIG 镜像声源参数包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using UnityEngine;

public class AkImageSourceParams : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x1FDA5A4
    internal AkImageSourceParams(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FDA5E4
    internal static IntPtr getCPtr(AkImageSourceParams obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1FDA634
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FDA668
    ~AkImageSourceParams()
    {
        Dispose();
    }

    // RVA: 0x1FDA6D8
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkImageSourceParams(swigCPtr);   // 0x1FDA770
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FDA804
    public AkImageSourceParams()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkImageSourceParams__SWIG_0();   // 0x1FDA858
        swigCMemOwn = true;
    }

    // RVA: 0x1FDA888
    public AkImageSourceParams(Vector3 in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkImageSourceParams__SWIG_1(
            in_sourcePosition, in_fDistanceScalingFactor, in_fLevel);   // 0x1FDA8E4
        swigCMemOwn = true;
    }

    // RVA: 0x1FDA94C
    public Vector3 sourcePosition
    {
        set { AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_sourcePosition_set(swigCPtr, value); }   // 0x1FDA9E0
        // RVA: 0x1FDA9E0
        get { return AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_sourcePosition_get(swigCPtr); }
    }

    // RVA: 0x1FDAA4C
    public float fDistanceScalingFactor
    {
        set { AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_fDistanceScalingFactor_set(swigCPtr, value); }   // 0x1FDAAC8
        // RVA: 0x1FDAAC8
        get { return AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_fDistanceScalingFactor_get(swigCPtr); }
    }

    // RVA: 0x1FDAB34
    public float fLevel
    {
        set { AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_fLevel_set(swigCPtr, value); }   // 0x1FDABB0
        // RVA: 0x1FDABB0
        get { return AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_fLevel_get(swigCPtr); }
    }

    // RVA: 0x1FDAC1C
    public float fDiffraction
    {
        set { AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_fDiffraction_set(swigCPtr, value); }   // 0x1FDAC98
        // RVA: 0x1FDAC98
        get { return AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_fDiffraction_get(swigCPtr); }
    }

    // RVA: 0x1FDAD04
    public byte uDiffractionEmitterSide
    {
        set { AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_uDiffractionEmitterSide_set(swigCPtr, value); }   // 0x1FDAD80
        // RVA: 0x1FDAD80
        get { return AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_uDiffractionEmitterSide_get(swigCPtr); }
    }

    // RVA: 0x1FDADEC
    public byte uDiffractionListenerSide
    {
        set { AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_uDiffractionListenerSide_set(swigCPtr, value); }   // 0x1FDAE68
        // RVA: 0x1FDAE68
        get { return AkSoundEnginePINVOKE.CSharp_AkImageSourceParams_uDiffractionListenerSide_get(swigCPtr); }
    }
}
