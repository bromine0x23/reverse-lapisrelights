// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkMusicSyncCallbackInfo : AkCallbackInfo
{
    private IntPtr swigCPtr; // 0x20

    // RVA: 0x1593600
    internal AkMusicSyncCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1593694
    internal static IntPtr getCPtr(AkMusicSyncCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x15936E4
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1593770
    ~AkMusicSyncCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x15937E0
    public override void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkMusicSyncCallbackInfo(swigCPtr);
                }
                swigCPtr = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
            base.Dispose();
        }
    }

    // RVA: 0x1593918
    public uint playingID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_playingID_get(swigCPtr); }
    }

    // RVA: 0x1593984
    public int segmentInfo_iCurrentPosition
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_iCurrentPosition_get(swigCPtr); }
    }

    // RVA: 0x15939F0
    public int segmentInfo_iPreEntryDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPreEntryDuration_get(swigCPtr); }
    }

    // RVA: 0x1593A5C
    public int segmentInfo_iActiveDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_iActiveDuration_get(swigCPtr); }
    }

    // RVA: 0x1593AC8
    public int segmentInfo_iPostExitDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPostExitDuration_get(swigCPtr); }
    }

    // RVA: 0x1593B34
    public int segmentInfo_iRemainingLookAheadTime
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_iRemainingLookAheadTime_get(swigCPtr); }
    }

    // RVA: 0x1593BA0
    public float segmentInfo_fBeatDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBeatDuration_get(swigCPtr); }
    }

    // RVA: 0x1593C0C
    public float segmentInfo_fBarDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBarDuration_get(swigCPtr); }
    }

    // RVA: 0x1593C78
    public float segmentInfo_fGridDuration
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridDuration_get(swigCPtr); }
    }

    // RVA: 0x1593CE4
    public float segmentInfo_fGridOffset
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridOffset_get(swigCPtr); }
    }

    // RVA: 0x1593D50
    public AkCallbackType musicSyncType
    {
        get { return (AkCallbackType)AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_musicSyncType_get(swigCPtr); }
    }

    // RVA: 0x1593DBC
    public string userCueName
    {
        get { return AkSoundEngine.StringFromIntPtrString(AkSoundEnginePINVOKE.CSharp_AkMusicSyncCallbackInfo_userCueName_get(swigCPtr)); }
    }

    // RVA: 0x1593E58
    public AkMusicSyncCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkMusicSyncCallbackInfo(), true)
    {
    }
}
