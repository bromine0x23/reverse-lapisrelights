// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScenarioBehaviourLua
//  来源：dump_model.json + IDA ARM64（smallbatch13.json）
// =============================================================================

using UnityEngine.Playables;
using TimeLine;

public class ScenarioBehaviourLua : TimeLine.Behaviour
{
    public ScenarioClipLua Clip
    {
        // RVA: 0x1B7987C
        get { return context.clip as ScenarioClipLua; }
    }

    public Oz.Timeline.ScenarioMixer Mixer
    {
        // RVA: 0x1B7990C
        get { return context.mixer as Oz.Timeline.ScenarioMixer; }
    }

    public Oz.Timeline.ScenarioTack Track
    {
        // RVA: 0x1B7999C
        get { return context.track as Oz.Timeline.ScenarioTack; }
    }

    // RVA: 0x1B79A2C
    public override void OnSecoundFrame(Playable playable, FrameData info, object playerData)
    {
        base.OnSecoundFrame(playable, info, playerData);

        if (ScenarioKit.Instance != null)
        {
        }
    }

    // RVA: 0x1B79BC0
    public ScenarioBehaviourLua() : base() { }
}
