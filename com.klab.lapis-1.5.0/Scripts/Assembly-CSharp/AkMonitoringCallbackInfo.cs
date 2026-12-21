// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkMonitoringCallbackInfo : IDisposable
{
    private IntPtr swigCPtr; // 0x10
    protected bool swigCMemOwn; // 0x18

    // RVA: 0x1592770
    internal AkMonitoringCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x15927B0
    internal static IntPtr getCPtr(AkMonitoringCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1592800
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1592834
    ~AkMonitoringCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x15928A4
    public virtual void Dispose()
    {
        lock (this)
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
            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x15929D0
    public AkMonitorErrorCode errorCode
    {
        get { return (AkMonitorErrorCode)AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_errorCode_get(swigCPtr); }
    }

    // RVA: 0x1592A3C
    public AkMonitorErrorLevel errorLevel
    {
        get { return (AkMonitorErrorLevel)AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_errorLevel_get(swigCPtr); }
    }

    // RVA: 0x1592AA8
    public uint playingID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_playingID_get(swigCPtr); }
    }

    // RVA: 0x1592B14
    public ulong gameObjID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_gameObjID_get(swigCPtr); }
    }

    // RVA: 0x1592B80
    public string message
    {
        get { return AkSoundEngine.StringFromIntPtrOSString(AkSoundEnginePINVOKE.CSharp_AkMonitoringCallbackInfo_message_get(swigCPtr)); }
    }

    // RVA: 0x1592C80
    public AkMonitoringCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkMonitoringCallbackInfo(), true)
    {
    }
}
