// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkImageSourceSettings（Wwise SWIG 镜像声源设置包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using UnityEngine;

public class AkImageSourceSettings : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x1FDAED4
    internal AkImageSourceSettings(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FDAF14
    internal static IntPtr getCPtr(AkImageSourceSettings obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1FDAF64
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FDAF98
    ~AkImageSourceSettings()
    {
        Dispose();
    }

    // RVA: 0x1FDB008
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkImageSourceSettings(swigCPtr);   // 0x1FDB0A0
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FDB134
    public AkImageSourceSettings()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkImageSourceSettings__SWIG_0();   // 0x1FDB188
        swigCMemOwn = true;
    }

    // RVA: 0x1FDB1B8
    public AkImageSourceSettings(Vector3 in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkImageSourceSettings__SWIG_1(
            in_sourcePosition, in_fDistanceScalingFactor, in_fLevel);   // 0x1FDB214
        swigCMemOwn = true;
    }

    // RVA: 0x1FDB27C
    public void SetOneTexture(uint in_texture)
    {
        AkSoundEnginePINVOKE.CSharp_AkImageSourceSettings_SetOneTexture(swigCPtr, in_texture);   // 0x1FDB2F8
    }

    // RVA: 0x1FDB2F8
    public void SetName(string in_pName)
    {
        AkSoundEnginePINVOKE.CSharp_AkImageSourceSettings_SetName(swigCPtr, in_pName);   // 0x1FDB374
    }

    // RVA: 0x1FDB374
    public AkImageSourceParams params_
    {
        set { AkSoundEnginePINVOKE.CSharp_AkImageSourceSettings_params__set(swigCPtr, AkImageSourceParams.getCPtr(value)); }   // 0x1FDB418
        // RVA: 0x1FDB41C
        get
        {
            IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkImageSourceSettings_params__get(swigCPtr);   // 0x1FDB47C
            return cPtr == IntPtr.Zero ? null : new AkImageSourceParams(cPtr, false);                 // 0x1FDB48C
        }
    }
}
