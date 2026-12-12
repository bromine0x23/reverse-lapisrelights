// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTriangle（Wwise 几何三角形 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkTriangle : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1CBB600
    internal AkTriangle(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1CBB640
    internal static IntPtr getCPtr(AkTriangle obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1CBB690
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1CBB6C4（析构函数 → Finalize）
    ~AkTriangle()
    {
        Dispose();
    }

    // RVA: 0x1CBB734
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkTriangle(swigCPtr);
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1CBB860
    public AkTriangle()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkTriangle__SWIG_0();
        swigCMemOwn = true;
    }

    // RVA: 0x1CBB8E4
    public AkTriangle(ushort in_pt0, ushort in_pt1, ushort in_pt2, ushort in_surfaceInfo)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkTriangle__SWIG_1(in_pt0, in_pt1, in_pt2, in_surfaceInfo);
        swigCMemOwn = true;
    }

    // RVA: 0x1CB73A4
    public ushort point0
    {
        set { AkSoundEnginePINVOKE.CSharp_AkTriangle_point0_set(swigCPtr, value); }
        // RVA: 0x1CB7594
        get { return AkSoundEnginePINVOKE.CSharp_AkTriangle_point0_get(swigCPtr); }
    }

    // RVA: 0x1CB7420
    public ushort point1
    {
        set { AkSoundEnginePINVOKE.CSharp_AkTriangle_point1_set(swigCPtr, value); }
        // RVA: 0x1CB7600
        get { return AkSoundEnginePINVOKE.CSharp_AkTriangle_point1_get(swigCPtr); }
    }

    // RVA: 0x1CB749C
    public ushort point2
    {
        set { AkSoundEnginePINVOKE.CSharp_AkTriangle_point2_set(swigCPtr, value); }
        // RVA: 0x1CB766C
        get { return AkSoundEnginePINVOKE.CSharp_AkTriangle_point2_get(swigCPtr); }
    }

    // RVA: 0x1CB7518
    public ushort surface
    {
        set { AkSoundEnginePINVOKE.CSharp_AkTriangle_surface_set(swigCPtr, value); }
        // RVA: 0x1CBB998
        get { return AkSoundEnginePINVOKE.CSharp_AkTriangle_surface_get(swigCPtr); }
    }

    // RVA: 0x1CBBA04
    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkTriangle_Clear(swigCPtr);
    }

    // RVA: 0x1CBBA70
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkTriangle_GetSizeOf();
    }

    // RVA: 0x1CBBAD0
    public void Clone(AkTriangle other)
    {
        AkSoundEnginePINVOKE.CSharp_AkTriangle_Clone(swigCPtr, getCPtr(other));
    }
}
