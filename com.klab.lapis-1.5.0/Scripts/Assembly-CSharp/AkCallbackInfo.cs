// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkCallbackInfo : IDisposable
{
    private IntPtr swigCPtr; // 0x10
    protected bool swigCMemOwn; // 0x18

    // RVA: 0x1FC9320
    internal AkCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FC9360
    internal static IntPtr getCPtr(AkCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1FC93B0
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FC93E4
    ~AkCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1FC9454
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkCallbackInfo(swigCPtr);
                }
                swigCPtr = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FC9580
    public IntPtr pCookie
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkCallbackInfo_pCookie_get(swigCPtr); }
    }

    // RVA: 0x1FC95EC
    public ulong gameObjID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkCallbackInfo_gameObjID_get(swigCPtr); }
    }

    // RVA: 0x1FC9658
    public AkCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkCallbackInfo(), true)
    {
    }
}
