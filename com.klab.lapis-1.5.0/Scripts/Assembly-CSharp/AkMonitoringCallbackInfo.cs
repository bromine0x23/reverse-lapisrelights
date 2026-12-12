// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkMonitoringCallbackInfo（Wwise SWIG 回调信息包装器，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so
//  说明：仅还原 AkCallbackManager 使用的构造/setCPtr/getter 成员；
//        SWIG 对基类指针的 upcast 以同一 cPtr 简化。
// =============================================================================

using System;
using System.Runtime.InteropServices;

public class AkMonitoringCallbackInfo : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    internal AkMonitoringCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCPtr = cPtr;
        swigCMemOwn = cMemoryOwn;
    }

    public AkMonitoringCallbackInfo() : this(AkSoundEnginePINVOKE.CSharp_new_AkMonitoringCallbackInfo(), true)
    {
    }

    internal static IntPtr getCPtr(AkMonitoringCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    internal virtual void setCPtr(IntPtr cPtr)
    {
        swigCPtr = cPtr;
    }

    public AkMonitorErrorCode get_errorCode()
    {
        return (AkMonitorErrorCode)AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_errorCode_get(getCPtr(this));
    }

    public AkMonitorErrorLevel get_errorLevel()
    {
        return (AkMonitorErrorLevel)AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_errorLevel_get(getCPtr(this));
    }

    public uint get_playingID()
    {
        return AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_playingID_get(getCPtr(this));
    }

    public ulong get_gameObjID()
    {
        return AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_gameObjID_get(getCPtr(this));
    }

    public string get_message()
    {
        return Marshal.PtrToStringAnsi(AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_message_get(getCPtr(this)));
    }

    ~AkMonitoringCallbackInfo()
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
                AkSoundEnginePINVOKE.CSharp_delete_AkMonitoringCallbackInfo(swigCPtr);
            }
            swigCPtr = IntPtr.Zero;
        }
    }
}
