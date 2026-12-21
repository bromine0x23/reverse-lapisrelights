// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkDurationCallbackInfo : AkEventCallbackInfo
{
    private IntPtr swigCPtr; // 0x28

    // RVA: 0x1FCC704
    internal AkDurationCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkDurationCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD2AD0
    internal static IntPtr getCPtr(AkDurationCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1FD2B20
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkDurationCallbackInfo_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD2C3C
    ~AkDurationCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1FD2D0C
    public override void Dispose()
    {
        lock (this)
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
            GC.SuppressFinalize(this);
            base.Dispose();
        }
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

    // RVA: 0x1FD3190
    public AkDurationCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkDurationCallbackInfo(), true)
    {
    }
}
