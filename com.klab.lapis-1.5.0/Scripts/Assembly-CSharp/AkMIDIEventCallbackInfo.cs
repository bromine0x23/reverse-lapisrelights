// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkMIDIEventCallbackInfo（Wwise SWIG 回调信息包装器，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so
//  说明：仅还原 AkCallbackManager 使用的构造/setCPtr/getter 成员；
//        SWIG 对基类指针的 upcast 以同一 cPtr 简化。
// =============================================================================

using System;

public class AkMIDIEventCallbackInfo : AkCallbackInfo
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    internal AkMIDIEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn) : base(cPtr, cMemoryOwn)
    {
        swigCPtr = cPtr;
        swigCMemOwn = cMemoryOwn;
    }

    public AkMIDIEventCallbackInfo() : this(AkSoundEnginePINVOKE.CSharp_new_AkMIDIEventCallbackInfo(), true)
    {
    }

    internal static IntPtr getCPtr(AkMIDIEventCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(cPtr);
        swigCPtr = cPtr;
    }

    ~AkMIDIEventCallbackInfo()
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
                AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEventCallbackInfo(swigCPtr);
            }
            swigCPtr = IntPtr.Zero;
        }
        base.Dispose(disposing);
    }
}
