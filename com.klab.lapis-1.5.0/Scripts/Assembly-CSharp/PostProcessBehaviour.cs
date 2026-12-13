// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PostProcessBehaviour
//  来源：dump_model.json + IDA ARM64（0x153E28C / 0x153E31C / 0x153E3AC）
// =============================================================================

using TimeLine;

public class PostProcessBehaviour : Behaviour
{
    public PostProcessClip Clip
    {
        // RVA: 0x153E28C
        get { return context.clip as PostProcessClip; }
    }

    public PostProcessMixer Mixer
    {
        // RVA: 0x153E31C
        get { return context.mixer as PostProcessMixer; }
    }

    public PostProcessTrack Track
    {
        // RVA: 0x153E3AC
        get { return context.track as PostProcessTrack; }
    }

    // RVA: 0x153E43C
    public PostProcessBehaviour() : base() { }
}
