// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkMarkerCallbackInfo : AkEventCallbackInfo
{
    private IntPtr swigCPtr; // 0x28

    // RVA: 0x1591804
    internal AkMarkerCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkMarkerCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1591898
    internal static IntPtr getCPtr(AkMarkerCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x15918E8
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkMarkerCallbackInfo_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1591974
    ~AkMarkerCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x15919E4
    public override void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkMarkerCallbackInfo(swigCPtr);
                }
                swigCPtr = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
            base.Dispose();
        }
    }

    // RVA: 0x1591B1C
    public uint uIdentifier
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMarkerCallbackInfo_uIdentifier_get(swigCPtr); }
    }

    // RVA: 0x1591B88
    public uint uPosition
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMarkerCallbackInfo_uPosition_get(swigCPtr); }
    }

    // RVA: 0x1591BF4
    public string strLabel
    {
        get { return AkSoundEngine.StringFromIntPtrString(AkSoundEnginePINVOKE.CSharp_AkMarkerCallbackInfo_strLabel_get(swigCPtr)); }
    }

    // RVA: 0x1591CF8
    public AkMarkerCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkMarkerCallbackInfo(), true)
    {
    }
}
