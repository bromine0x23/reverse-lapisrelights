// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkMIDIEventCallbackInfo : AkEventCallbackInfo
{
    private IntPtr swigCPtr; // 0x28

    // RVA: 0x15901B8
    internal AkMIDIEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x159024C
    internal static IntPtr getCPtr(AkMIDIEventCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x159029C
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1590328
    ~AkMIDIEventCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1590398
    public override void Dispose()
    {
        lock (this)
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
            GC.SuppressFinalize(this);
            base.Dispose();
        }
    }

    // RVA: 0x15904D0
    public byte byChan
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byChan_get(swigCPtr); }
    }

    // RVA: 0x159053C
    public byte byParam1
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byParam1_get(swigCPtr); }
    }

    // RVA: 0x15905A8
    public byte byParam2
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byParam2_get(swigCPtr); }
    }

    // RVA: 0x1590614
    public AkMIDIEventTypes byType
    {
        get { return (AkMIDIEventTypes)AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byType_get(swigCPtr); }
    }

    // RVA: 0x1590680
    public byte byOnOffNote
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byOnOffNote_get(swigCPtr); }
    }

    // RVA: 0x15906EC
    public byte byVelocity
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byVelocity_get(swigCPtr); }
    }

    // RVA: 0x1590758
    public AkMIDICcTypes byCc
    {
        get { return (AkMIDICcTypes)AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byCc_get(swigCPtr); }
    }

    // RVA: 0x15907C4
    public byte byCcValue
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byCcValue_get(swigCPtr); }
    }

    // RVA: 0x1590830
    public byte byValueLsb
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byValueLsb_get(swigCPtr); }
    }

    // RVA: 0x159089C
    public byte byValueMsb
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byValueMsb_get(swigCPtr); }
    }

    // RVA: 0x1590908
    public byte byAftertouchNote
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byAftertouchNote_get(swigCPtr); }
    }

    // RVA: 0x1590974
    public byte byNoteAftertouchValue
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byNoteAftertouchValue_get(swigCPtr); }
    }

    // RVA: 0x15909E0
    public byte byChanAftertouchValue
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byChanAftertouchValue_get(swigCPtr); }
    }

    // RVA: 0x1590A4C
    public byte byProgramNum
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEventCallbackInfo_byProgramNum_get(swigCPtr); }
    }

    // RVA: 0x1590AB8
    public AkMIDIEventCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkMIDIEventCallbackInfo(), true)
    {
    }
}
