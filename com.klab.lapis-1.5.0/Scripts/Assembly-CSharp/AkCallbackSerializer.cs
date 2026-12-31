// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCallbackSerializer（Wwise SWIG 包装器，全局命名空间）
//  来源：Il2CppDumper 元数据 + libil2cpp.so
//  已还原：Init/Term/Lock/Unlock/SetLocalOutput/AudioSourceChangeCallbackFunc、
//          构造/Dispose/getCPtr/setCPtr。
// =============================================================================

using System;

public class AkCallbackSerializer : IDisposable
{
    private IntPtr swigCPtr;      // 0x10
    protected bool swigCMemOwn;   // 0x18

    // RVA: 0x1FCCD50
    internal AkCallbackSerializer(IntPtr cPtr, bool cMemoryOwn)
    {
        swigCPtr = cPtr;
        swigCMemOwn = cMemoryOwn;
    }

    // RVA: 0x1FCCD90
    internal static IntPtr getCPtr(AkCallbackSerializer obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1FCCDE0
    internal virtual void setCPtr(IntPtr cPtr)
    {
        Dispose();
        swigCPtr = cPtr;
    }

    // RVA: 0x1FCCE14
    ~AkCallbackSerializer()
    {
        Dispose();
    }

    // RVA: 0x1FCCE84
    public virtual void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkCallbackSerializer(swigCPtr);
                }
                swigCPtr = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
        }
    }

    // RVA: 0x1FCD048
    public AkCallbackSerializer()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkCallbackSerializer(), true)
    {
    }

    // RVA: 0x1FCA9CC
    public static AKRESULT Init(IntPtr in_pMemory, uint in_uSize)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkCallbackSerializer_Init(in_pMemory, in_uSize);
    }

    // RVA: 0x1FCAB20
    public static void Term()
    {
        AkSoundEnginePINVOKE.CSharp_AkCallbackSerializer_Term();
    }

    // RVA: 0x1FCB8D4
    public static IntPtr Lock()
    {
        return AkSoundEnginePINVOKE.CSharp_AkCallbackSerializer_Lock();
    }

    // RVA: 0x1FCC2EC
    public static void Unlock()
    {
        AkSoundEnginePINVOKE.CSharp_AkCallbackSerializer_Unlock();
    }

    // RVA: 0x1FCAC04
    public static void SetLocalOutput(uint in_uErrorLevel)
    {
        AkSoundEnginePINVOKE.CSharp_AkCallbackSerializer_SetLocalOutput(in_uErrorLevel);
    }

    // RVA: 0x1FCCFB0
    public static AKRESULT AudioSourceChangeCallbackFunc(bool in_bOtherAudioPlaying, object in_pCookie)
    {
        IntPtr cookie = in_pCookie != null ? (IntPtr)in_pCookie.GetHashCode() : IntPtr.Zero;
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AkCallbackSerializer_AudioSourceChangeCallbackFunc(
            in_bOtherAudioPlaying, cookie);
    }
}
