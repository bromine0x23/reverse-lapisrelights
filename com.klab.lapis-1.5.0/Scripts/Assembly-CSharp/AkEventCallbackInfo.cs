// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEventCallbackInfo（Wwise SWIG 回调信息包装器，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so
//  说明：仅还原 AkCallbackManager 使用的构造/setCPtr/getter 成员；
//        SWIG 对基类指针的 upcast 以同一 cPtr 简化。
// =============================================================================

using System;

public class AkEventCallbackInfo : AkCallbackInfo
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    internal AkEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn) : base(cPtr, cMemoryOwn)
    {
        swigCPtr = cPtr;
        swigCMemOwn = cMemoryOwn;
    }

    public AkEventCallbackInfo() : this(AkSoundEnginePINVOKE.CSharp_new_AkEventCallbackInfo(), true)
    {
    }

    internal static IntPtr getCPtr(AkEventCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(cPtr);
        swigCPtr = cPtr;
    }

    ~AkEventCallbackInfo()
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
                AkSoundEnginePINVOKE.CSharp_delete_AkEventCallbackInfo(swigCPtr);
            }
            swigCPtr = IntPtr.Zero;
        }
        base.Dispose(disposing);
    }

    // RVA: 0x1FD5CB4
    public uint playingID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkEventCallbackInfo_playingID_get(swigCPtr); }
    }

    // RVA: 0x1FD5D20
    public uint eventID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkEventCallbackInfo_eventID_get(swigCPtr); }
    }
}
