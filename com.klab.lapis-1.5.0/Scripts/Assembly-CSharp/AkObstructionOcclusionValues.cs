// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkObstructionOcclusionValues（Wwise 遮挡/闭塞值 SWIG 包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkObstructionOcclusionValues : IDisposable
{
    private IntPtr swigCPtr;        // 0x10
    protected bool swigCMemOwn;     // 0x18

    // RVA: 0x1595164
    internal AkObstructionOcclusionValues(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x15951A4
    internal static IntPtr getCPtr(AkObstructionOcclusionValues obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x15951F4
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1595228（析构函数 → Finalize）
    ~AkObstructionOcclusionValues()
    {
        Dispose();
    }

    // RVA: 0x1595298
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkObstructionOcclusionValues(swigCPtr);   // 0x1595330
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x15953C4
    public float occlusion
    {
        set { AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_occlusion_set(swigCPtr, value); }
        // RVA: 0x1595440
        get { return AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_occlusion_get(swigCPtr); }
    }

    // RVA: 0x15954AC
    public float obstruction
    {
        set { AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_obstruction_set(swigCPtr, value); }
        // RVA: 0x1595528
        get { return AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_obstruction_get(swigCPtr); }
    }

    // RVA: 0x1595594
    public void Clear()
    {
        AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_Clear(swigCPtr);
    }

    // RVA: 0x1595600
    public static int GetSizeOf()
    {
        return AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_GetSizeOf();
    }

    // RVA: 0x1595660
    public void Clone(AkObstructionOcclusionValues other)
    {
        AkSoundEnginePINVOKE.CSharp_AkObstructionOcclusionValues_Clone(swigCPtr, getCPtr(other));
    }

    // RVA: 0x1595708
    public AkObstructionOcclusionValues()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkObstructionOcclusionValues();   // 0x1595760
        swigCMemOwn = true;
    }
}
