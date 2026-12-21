// Wwise SWIG — Assembly-CSharp 1.5.0, ARM64
using System;

public class AkMusicPlaylistCallbackInfo : AkEventCallbackInfo
{
    private IntPtr swigCPtr; // 0x28

    // RVA: 0x1592D7C
    internal AkMusicPlaylistCallbackInfo(IntPtr cPtr, bool cMemoryOwn)
        : base(AkSoundEnginePINVOKE.CSharp_AkMusicPlaylistCallbackInfo_SWIGUpcast(cPtr), cMemoryOwn)
    {
        swigCPtr = cPtr;
    }

    // RVA: 0x1592E10
    internal static IntPtr getCPtr(AkMusicPlaylistCallbackInfo obj)
    {
        return obj == null ? IntPtr.Zero : obj.swigCPtr;
    }

    // RVA: 0x1592E60
    internal override void setCPtr(IntPtr cPtr)
    {
        base.setCPtr(AkSoundEnginePINVOKE.CSharp_AkMusicPlaylistCallbackInfo_SWIGUpcast(cPtr));
        swigCPtr = cPtr;
    }

    // RVA: 0x1592EEC
    ~AkMusicPlaylistCallbackInfo()
    {
        Dispose();
    }

    // RVA: 0x1592F5C
    public override void Dispose()
    {
        lock (this)
        {
            if (swigCPtr != IntPtr.Zero)
            {
                if (swigCMemOwn)
                {
                    swigCMemOwn = false;
                    AkSoundEnginePINVOKE.CSharp_delete_AkMusicPlaylistCallbackInfo(swigCPtr);
                }
                swigCPtr = IntPtr.Zero;
            }
            GC.SuppressFinalize(this);
            base.Dispose();
        }
    }

    // RVA: 0x1593094
    public uint playlistID
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicPlaylistCallbackInfo_playlistID_get(swigCPtr); }
    }

    // RVA: 0x1593100
    public uint uNumPlaylistItems
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicPlaylistCallbackInfo_uNumPlaylistItems_get(swigCPtr); }
    }

    // RVA: 0x159316C
    public uint uPlaylistSelection
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicPlaylistCallbackInfo_uPlaylistSelection_get(swigCPtr); }
    }

    // RVA: 0x15931D8
    public uint uPlaylistItemDone
    {
        get { return AkSoundEnginePINVOKE.CSharp_AkMusicPlaylistCallbackInfo_uPlaylistItemDone_get(swigCPtr); }
    }

    // RVA: 0x1593244
    public AkMusicPlaylistCallbackInfo()
        : this(AkSoundEnginePINVOKE.CSharp_new_AkMusicPlaylistCallbackInfo(), true)
    {
    }
}
