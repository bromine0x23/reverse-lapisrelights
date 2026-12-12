// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkDiffractionPathInfo（Wwise 衍射路径信息 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkDiffractionPathInfo : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18
    public const uint kMaxNodes = 8;

    // RVA: 0x1FD1DC8
    internal AkDiffractionPathInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD1E08
    internal static IntPtr getCPtr(AkDiffractionPathInfo obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1FD1E58
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD1E8C（析构函数 → Finalize）
    ~AkDiffractionPathInfo()
    {
        Dispose();
    }

    // RVA: 0x1FD1EFC
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkDiffractionPathInfo(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FD2028
    public AkTransform virtualPos
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_virtualPos_set(swigCPtr, AkTransform.getCPtr(value)); }
        // RVA: 0x1FD20B8
        get
        {
            IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_virtualPos_get(swigCPtr);   // 0x1FD2118

            // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x1FD2128）。
            return cPtr == IntPtr.Zero ? null : new AkTransform(cPtr, false);
        }
    }

    // RVA: 0x1FD2168
    public uint nodeCount
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_nodeCount_set(swigCPtr, value); }
        // RVA: 0x1FD21E4
        get { return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_nodeCount_get(swigCPtr); }
    }

    // RVA: 0x1FD2250
    public float diffraction
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_diffraction_set(swigCPtr, value); }
        // RVA: 0x1FD22CC
        get { return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_diffraction_get(swigCPtr); }
    }

    // RVA: 0x1FD2338
    public float totLength
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_totLength_set(swigCPtr, value); }
        // RVA: 0x1FD23B4
        get { return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_totLength_get(swigCPtr); }
    }

    // RVA: 0x1FD2420
    public float obstructionValue
    {
        set { AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_obstructionValue_set(swigCPtr, value); }
        // RVA: 0x1FD249C
        get { return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_obstructionValue_get(swigCPtr); }
    }

    // RVA: 0x1FD2508
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_GetSizeOf();
    }

    // RVA: 0x1FD2568
    public Vector3 GetNodes(uint idx)
    {
        return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_GetNodes(swigCPtr, idx);
    }

    // RVA: 0x1FD25E4
    public float GetAngles(uint idx)
    {
        return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_GetAngles(swigCPtr, idx);
    }

    // RVA: 0x1FD2660
    public ulong GetPortals(uint idx)
    {
        return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_GetPortals(swigCPtr, idx);
    }

    // RVA: 0x1FD26DC
    public ulong GetRooms(uint idx)
    {
        return AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_GetRooms(swigCPtr, idx);
    }

    // RVA: 0x1FD2758
    public void Clone(AkDiffractionPathInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkDiffractionPathInfo_Clone(swigCPtr, getCPtr(other));
    }

    // RVA: 0x1FD2800
    public AkDiffractionPathInfo()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkDiffractionPathInfo();
        swigCMemOwn = true;
    }
}
