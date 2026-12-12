// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkAudioInterruptionCallbackInfo（Wwise SWIG 中断回调信息包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkAudioInterruptionCallbackInfo : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x163F824
    internal AkAudioInterruptionCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x163F864
    internal static IntPtr getCPtr(AkAudioInterruptionCallbackInfo obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x163F8B4
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x163F8E8
    ~AkAudioInterruptionCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x163F958
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkAudioInterruptionCallbackInfo(swigCPtr);   // 0x163F9F0
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x163FA84
    public bool bEnterInterruption
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioInterruptionCallbackInfo_bEnterInterruption_get(swigCPtr); }
    }

    // RVA: 0x163FAF0
    public AkAudioInterruptionCallbackInfo()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkAudioInterruptionCallbackInfo();   // 0x163FB44
        swigCMemOwn = true;
    }
}
