// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkReflectionPathInfo（Wwise 反射路径信息 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkReflectionPathInfo : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x159BA14
    internal AkReflectionPathInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x159BA54
    internal static IntPtr getCPtr(AkReflectionPathInfo obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x159BAA4
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x159BAD8（析构函数 → Finalize）
    ~AkReflectionPathInfo()
    {
        Dispose();
    }

    // RVA: 0x159BB48
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkReflectionPathInfo(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x159BC74
    public Vector3 imageSource
    {
        set { AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_imageSource_set(swigCPtr, value); }
        // RVA: 0x159BD08
        get { return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_imageSource_get(swigCPtr); }
    }

    // RVA: 0x159BD74
    public uint numPathPoints
    {
        set { AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_numPathPoints_set(swigCPtr, value); }
        // RVA: 0x159BDF0
        get { return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_numPathPoints_get(swigCPtr); }
    }

    // RVA: 0x159BE5C
    public uint numReflections
    {
        set { AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_numReflections_set(swigCPtr, value); }
        // RVA: 0x159BED8
        get { return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_numReflections_get(swigCPtr); }
    }

    // RVA: 0x159BF44
    public float level
    {
        set { AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_level_set(swigCPtr, value); }
        // RVA: 0x159BFC0
        get { return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_level_get(swigCPtr); }
    }

    // RVA: 0x159C02C
    public bool isOccluded
    {
        set { AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_isOccluded_set(swigCPtr, value); }
        // RVA: 0x159C0A8
        get { return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_isOccluded_get(swigCPtr); }
    }

    // RVA: 0x159C114
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_GetSizeOf();
    }

    // RVA: 0x159C174
    public Vector3 GetPathPoint(uint idx)
    {
        return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_GetPathPoint(swigCPtr, idx);
    }

    // RVA: 0x159C1F0
    public AkAcousticSurface GetAcousticSurface(uint idx)
    {
        // 汇编不判空，直接以返回指针构造包装对象（0x159C288）。
        return new AkAcousticSurface(
            AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_GetAcousticSurface(swigCPtr, idx), false);
    }

    // RVA: 0x159C2A0
    public float GetDiffraction(uint idx)
    {
        return AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_GetDiffraction(swigCPtr, idx);
    }

    // RVA: 0x159C31C
    public void Clone(AkReflectionPathInfo other)
    {
        AkSoundEnginePINVOKE.CSharp_AkReflectionPathInfo_Clone(swigCPtr, getCPtr(other));
    }

    // RVA: 0x159C3C4
    public AkReflectionPathInfo()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkReflectionPathInfo();
        swigCMemOwn = true;
    }
}
