// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkDynamicSequenceItemCallbackInfo : AkCallbackInfo
{
    private IntPtr swigCPtr; // 0x20

    // RVA: 0x1FCC668
    internal AkDynamicSequenceItemCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkDynamicSequenceItemCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD417C
    internal static IntPtr getCPtr(AkDynamicSequenceItemCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1FD41CC
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkDynamicSequenceItemCallbackInfo_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1FD4260
    ~AkDynamicSequenceItemCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1FD42C8
    public override void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkDynamicSequenceItemCallbackInfo(swigCPtr);
                }
                swigCPtr = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
            base.Dispose();
        }
    }

    // RVA: 0x1FD43FC
    public uint playingID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDynamicSequenceItemCallbackInfo_playingID_get(swigCPtr); }
    }

    // RVA: 0x1FD4468
    public uint audioNodeID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDynamicSequenceItemCallbackInfo_audioNodeID_get(swigCPtr); }
    }

    // RVA: 0x1FD44D4
    public IntPtr pCustomInfo
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkDynamicSequenceItemCallbackInfo_pCustomInfo_get(swigCPtr); }
    }

    // RVA: 0x1FD4540
    public AkDynamicSequenceItemCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkDynamicSequenceItemCallbackInfo(), true)
    {
    }
}
