// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkAudioSourceChangeCallbackInfo : IDisposable
{
    private IntPtr swigCPtr; // 0x10
    protected bool swigCMemOwn; // 0x18

    // RVA: 0x1640CD8
    internal AkAudioSourceChangeCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCMemOwn = cMemoryOwn;
        swigCPtr = cPtr;
    }

    // RVA: 0x1640D18
    internal static IntPtr getCPtr(AkAudioSourceChangeCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1640D68
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1640D9C
    ~AkAudioSourceChangeCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1640E0C
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkAudioSourceChangeCallbackInfo(swigCPtr);
                }
                swigCPtr = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1640F38
    public bool bOtherAudioPlaying
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkAudioSourceChangeCallbackInfo_bOtherAudioPlaying_get(swigCPtr); }
    }

    // RVA: 0x1640FA4
    public AkAudioSourceChangeCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkAudioSourceChangeCallbackInfo(), true)
    {
    }
}
