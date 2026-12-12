// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkBankCallbackInfo（Wwise SWIG 回调信息包装器，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so
//  说明：仅还原 AkCallbackManager 使用的构造/setCPtr/getter 成员；
//        SWIG 对基类指针的 upcast 以同一 cPtr 简化。
// =============================================================================

using System;

public class AkBankCallbackInfo : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    internal AkBankCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCPtr = cPtr;
        swigCMemOwn = cMemoryOwn;
    }

    public AkBankCallbackInfo() : this(AkSoundEnginePINVOKE.CSharp_new_AkBankCallbackInfo(), true)
    {
    }

    internal static IntPtr getCPtr(AkBankCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    internal virtual void setCPtr(IntPtr cPtr)
    {
        swigCPtr = cPtr;
    }

    public uint get_bankID()
    {
        return AkSoundEnginePINVOKE.CSharp_AkBankCallbackInfo_bankID_get(getCPtr(this));
    }

    public IntPtr get_inMemoryBankPtr()
    {
        return AkSoundEnginePINVOKE.CSharp_AkBankCallbackInfo_inMemoryBankPtr_get(getCPtr(this));
    }

    public AKRESULT get_loadResult()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkBankCallbackInfo_loadResult_get(getCPtr(this));
    }

    ~AkBankCallbackInfo()
    {
        Dispose(false);
    }

    public virtual void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (swigCPtr != IntPtr.Zero)
        {
            if (swigCMemOwn)
            {
                swigCMemOwn = false;
                AkSoundEnginePINVOKE.CSharp_delete_AkBankCallbackInfo(swigCPtr);
            }
            swigCPtr = IntPtr.Zero;
        }
    }
}
