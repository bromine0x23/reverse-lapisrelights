// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkBankCallbackInfo : IDisposable
{
    private IntPtr swigCPtr; // 0x10
    protected bool swigCMemOwn; // 0x18

    // RVA: 0x1FC6730
    internal AkBankCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1FC6770
    internal static IntPtr getCPtr(AkBankCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1FC67C0
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FC67F4
    ~AkBankCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1FC6864
    public virtual void Dispose()
    {
        lock (this)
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
            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FC6990
    public uint bankID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkBankCallbackInfo_bankID_get(swigCPtr); }
    }

    // RVA: 0x1FC69FC
    public IntPtr inMemoryBankPtr
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkBankCallbackInfo_inMemoryBankPtr_get(swigCPtr); }
    }

    // RVA: 0x1FC6A68
    public AKRESULT loadResult
    {
        get { return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkBankCallbackInfo_loadResult_get(swigCPtr); }
    }

    // RVA: 0x1FC6AD4
    public AkBankCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkBankCallbackInfo(), true)
    {
    }
}
