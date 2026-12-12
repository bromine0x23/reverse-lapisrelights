// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSerializedCallbackHeader（Wwise SWIG 序列化回调头包装，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;

public class AkSerializedCallbackHeader : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x15A2508
    internal AkSerializedCallbackHeader(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x15A2548
    internal static IntPtr getCPtr(AkSerializedCallbackHeader obj)
    {
        return obj != null ? obj.swigCPtr : IntPtr.Zero;
    }

    // RVA: 0x15A2598
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x15A25CC
    ~AkSerializedCallbackHeader()
    {
        Dispose();
    }

    // RVA: 0x15A263C
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkSerializedCallbackHeader(swigCPtr);   // 0x15A26D4
                }

                swigCPtr = IntPtr.Zero;
            }

            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x15A2768
    public IntPtr pPackage
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_pPackage_get(swigCPtr); }
    }

    // RVA: 0x15A27D4
    public AkSerializedCallbackHeader pNext
    {
        get
        {
            IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_pNext_get(swigCPtr);   // 0x15A2834
            return cPtr == IntPtr.Zero ? null : new AkSerializedCallbackHeader(cPtr, false);            // 0x15A2844
        }
    }

    // RVA: 0x15A2884
    public AkCallbackType eType
    {
        get { return (AkCallbackType)AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_eType_get(swigCPtr); }
    }

    // RVA: 0x15A28F0
    public IntPtr GetData()
    {
        return AkSoundEnginePINVOKE.CSharp_AkSerializedCallbackHeader_GetData(swigCPtr);
    }

    // RVA: 0x15A295C
    public AkSerializedCallbackHeader()
    {
        swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkSerializedCallbackHeader();   // 0x15A29B4
        swigCMemOwn = true;
    }
}
