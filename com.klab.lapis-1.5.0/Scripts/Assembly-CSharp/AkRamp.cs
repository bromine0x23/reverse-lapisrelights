// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRamp（Wwise SWIG 渐变结构包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkRamp : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x159B4C4
    internal AkRamp(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x159B504
    internal static IntPtr getCPtr(AkRamp obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x159B554
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x159B588
    ~AkRamp()
    {
        Dispose();
    }

    // RVA: 0x159B5F8
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkRamp(swigCPtr);   // 0x159B690
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x159B724
    public AkRamp()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkRamp__SWIG_0();   // 0x159B778
        swigCMemOwn = true;
    }

    // RVA: 0x159B7A8
    public AkRamp(float in_fPrev, float in_fNext)
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkRamp__SWIG_1(in_fPrev, in_fNext);   // 0x159B7FC
        swigCMemOwn = true;
    }

    // RVA: 0x159B844
    public float fPrev
    {
        // RVA: 0x159B844
        set { AkSoundEnginePINVOKE.CSharp_AkRamp_fPrev_set(swigCPtr, value); }
        // RVA: 0x159B8C0
        get { return AkSoundEnginePINVOKE.CSharp_AkRamp_fPrev_get(swigCPtr); }
    }

    // RVA: 0x159B92C
    public float fNext
    {
        // RVA: 0x159B92C
        set { AkSoundEnginePINVOKE.CSharp_AkRamp_fNext_set(swigCPtr, value); }
        // RVA: 0x159B9A8
        get { return AkSoundEnginePINVOKE.CSharp_AkRamp_fNext_get(swigCPtr); }
    }
}
