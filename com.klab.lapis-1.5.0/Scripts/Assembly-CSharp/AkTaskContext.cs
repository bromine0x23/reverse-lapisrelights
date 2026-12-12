// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTaskContext（Wwise SWIG 任务上下文包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkTaskContext : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x1CB854C
    internal AkTaskContext(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1CB858C
    internal static IntPtr getCPtr(AkTaskContext obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x1CB85DC
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1CB8610
    ~AkTaskContext()
    {
        Dispose();
    }

    // RVA: 0x1CB8680
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkTaskContext(swigCPtr);   // 0x1CB8718
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1CB87AC
    public uint uIdxThread
    {
        set { AkSoundEnginePINVOKE.CSharp_AkTaskContext_uIdxThread_set(swigCPtr, value); }   // 0x1CB8828
        // RVA: 0x1CB8828
        get { return AkSoundEnginePINVOKE.CSharp_AkTaskContext_uIdxThread_get(swigCPtr); }
    }

    // RVA: 0x1CB8894
    public AkTaskContext()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkTaskContext();   // 0x1CB88E8
        swigCMemOwn = true;
    }
}
