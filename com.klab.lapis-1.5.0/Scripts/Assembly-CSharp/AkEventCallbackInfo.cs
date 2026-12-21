// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkEventCallbackInfo : AkCallbackInfo
{
    private IntPtr swigCPtr; // 0x20

    // RVA: 0x1FCC5CC
    internal AkEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkEventCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD5C64
    internal static IntPtr getCPtr(AkEventCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1FD2BA8
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkEventCallbackInfo_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD2CA4
    ~AkEventCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1FD2E40
    public override void Dispose()
    {
        lock (this)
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
            GC.SuppressFinalize(this);
            base.Dispose();
        }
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

    // RVA: 0x1FD5D8C
    public AkEventCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkEventCallbackInfo(), true)
    {
    }
}
