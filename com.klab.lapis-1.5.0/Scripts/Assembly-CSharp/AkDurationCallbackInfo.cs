// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkDurationCallbackInfo（Wwise SWIG 回调信息包装器，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so
//  说明：仅还原 AkCallbackManager 使用的构造/setCPtr/getter 成员；
//        SWIG 对基类指针的 upcast 以同一 cPtr 简化。
// =============================================================================

using System;

public class AkDurationCallbackInfo : AkEventCallbackInfo
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    internal AkDurationCallbackInfo(IntPtr cPtr, bool cMemoryOwn) : base(cPtr, cMemoryOwn)
    {
        swigCPtr = cPtr;
        swigCMemOwn = cMemoryOwn;
    }

    public AkDurationCallbackInfo() : this(AkSoundEnginePINVOKE.CSharp_new_AkDurationCallbackInfo(), true)
    {
    }

    internal static IntPtr getCPtr(AkDurationCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(cPtr);
        swigCPtr = cPtr;
    }

    ~AkDurationCallbackInfo()
    {
        Dispose(false);
    }

    public virtual void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected override void Dispose(bool disposing)
    {
        if (swigCPtr != IntPtr.Zero)
        {
            if (swigCMemOwn)
            {
                swigCMemOwn = false;
                AkSoundEnginePINVOKE.CSharp_delete_AkDurationCallbackInfo(swigCPtr);
            }
            swigCPtr = IntPtr.Zero;
        }
        base.Dispose(disposing);
    }

    // RVA: 0x1FD2F74
    public float fDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDurationCallbackInfo_fDuration_get(swigCPtr); }
    }

    // RVA: 0x1FD2FE0
    public float fEstimatedDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDurationCallbackInfo_fEstimatedDuration_get(swigCPtr); }
    }

    // RVA: 0x1FD304C
    public uint audioNodeID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDurationCallbackInfo_audioNodeID_get(swigCPtr); }
    }

    // RVA: 0x1FD30B8
    public uint mediaID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDurationCallbackInfo_mediaID_get(swigCPtr); }
    }

    // RVA: 0x1FD3124
    public bool bStreaming
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDurationCallbackInfo_bStreaming_get(swigCPtr); }
    }
}
