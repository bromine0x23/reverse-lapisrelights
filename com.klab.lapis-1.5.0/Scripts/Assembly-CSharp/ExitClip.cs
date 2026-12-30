// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ExitClip / ExitBehaviour
//  来源：dump_model.json + IDA ARM64（0x174F078/0x174EDA8/0x174EE40）
// =============================================================================

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Oz.Timeline;
using TimeLine;

[System.Serializable] public class ExitClip : ScenarioClip
{
    public SceneReference PlayTimeLine;   // 0x38
    public string DialogID;               // 0x40

    // RVA: 0x174F078
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        ScriptPlayable<ExitBehaviour> playable = ScriptPlayable<ExitBehaviour>.Create(graph, 0);
        SetContext(playable.GetBehaviour());
        return playable;
    }

    // RVA: 0x174F154
    public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
    {
    }

    // RVA: 0x174F158
    public ExitClip() : base()
    {
        PlayTimeLine = new SceneReference();
    }
}
