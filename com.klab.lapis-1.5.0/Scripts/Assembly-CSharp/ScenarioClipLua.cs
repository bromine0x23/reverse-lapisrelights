// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScenarioClipLua
//  来源：dump_model.json + IDA ARM64（smallbatch12/13.json）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using TimeLine;

[Serializable]
public class ScenarioClipLua : TimeLine.Clip
{
    public string LuaData;   // 0x38

    // RVA: 0x1B7A620
    public override ClipCaps clipCaps
    {
        get { return ClipCaps.SpeedMultiplier; }
    }

    // RVA: 0x1B7A628
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        ScriptPlayable<ScenarioBehaviourLua> playable = ScriptPlayable<ScenarioBehaviourLua>.Create(graph, 0);
        SetContext(playable.GetBehaviour());
        return playable;
    }

    // RVA: 0x1B7A704
    public ScenarioClipLua() : base() { }
}
