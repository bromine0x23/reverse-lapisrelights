// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTransform（Wwise 空间变换 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkTransform : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1CBAD08
    internal AkTransform(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1CBAD48
    internal static IntPtr getCPtr(AkTransform obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1CBAD98
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1CBADCC（析构函数 → Finalize）
    ~AkTransform()
    {
        Dispose();
    }

    // RVA: 0x1CBAE3C
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkTransform(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1CBAF68
    public Vector3 Position()
    {
        return AkSoundEnginePINVOKE.CSharp_AkTransform_Position(swigCPtr);
    }

    // RVA: 0x1CBAFD4
    public Vector3 OrientationFront()
    {
        return AkSoundEnginePINVOKE.CSharp_AkTransform_OrientationFront(swigCPtr);
    }

    // RVA: 0x1CBB040
    public Vector3 OrientationTop()
    {
        return AkSoundEnginePINVOKE.CSharp_AkTransform_OrientationTop(swigCPtr);
    }

    // RVA: 0x1CBB0AC
    public void Set(Vector3 in_position, Vector3 in_orientationFront, Vector3 in_orientationTop)
    {
        AkSoundEnginePINVOKE.CSharp_AkTransform_Set__SWIG_0(swigCPtr, in_position, in_orientationFront, in_orientationTop);
    }

    // RVA: 0x1CBB1C0
    public void Set(float in_positionX, float in_positionY, float in_positionZ,
        float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ,
        float in_orientTopX, float in_orientTopY, float in_orientTopZ)
    {
        AkSoundEnginePINVOKE.CSharp_AkTransform_Set__SWIG_1(swigCPtr,
            in_positionX, in_positionY, in_positionZ,
            in_orientFrontX, in_orientFrontY, in_orientFrontZ,
            in_orientTopX, in_orientTopY, in_orientTopZ);
    }

    // RVA: 0x1CBB2EC
    public void SetPosition(Vector3 in_position)
    {
        AkSoundEnginePINVOKE.CSharp_AkTransform_SetPosition__SWIG_0(swigCPtr, in_position);
    }

    // RVA: 0x1CBB380
    public void SetPosition(float in_x, float in_y, float in_z)
    {
        AkSoundEnginePINVOKE.CSharp_AkTransform_SetPosition__SWIG_1(swigCPtr, in_x, in_y, in_z);
    }

    // RVA: 0x1CBB414
    public void SetOrientation(Vector3 in_orientationFront, Vector3 in_orientationTop)
    {
        AkSoundEnginePINVOKE.CSharp_AkTransform_SetOrientation__SWIG_0(swigCPtr, in_orientationFront, in_orientationTop);
    }

    // RVA: 0x1CBB4C8
    public void SetOrientation(float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ,
        float in_orientTopX, float in_orientTopY, float in_orientTopZ)
    {
        AkSoundEnginePINVOKE.CSharp_AkTransform_SetOrientation__SWIG_1(swigCPtr,
            in_orientFrontX, in_orientFrontY, in_orientFrontZ,
            in_orientTopX, in_orientTopY, in_orientTopZ);
    }

    // RVA: 0x1CBB57C
    public AkTransform()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkTransform();
        swigCMemOwn = true;
    }
}
