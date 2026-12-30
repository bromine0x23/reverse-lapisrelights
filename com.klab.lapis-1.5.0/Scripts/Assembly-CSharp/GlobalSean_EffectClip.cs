// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  EffectClip / EffectClip.EffectState（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-pipelines.json）
// =============================================================================

using System.Collections.Generic;
using Oz.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[System.Serializable] public class EffectClip : ScenarioClip
{
    public enum EffectTriger
    {
        once = 0,
        start = 1,
        end = 2,
    }

    [System.Serializable] public class EffectState
    {
        public SceneReference Effect;   // 0x10
        public SceneReference Pos;      // 0x18
        public float duration;          // 0x20
        public float free;              // 0x24
        [System.NonSerialized] public int handle;   // 0x28
        public EffectTriger triger;     // 0x2C

        // RVA: 0x1747FD0
        public EffectState() : base()
        {
            Effect = new SceneReference();
            Pos = new SceneReference();
            duration = -1f;
            free = 1f;
        }
    }

    public List<EffectState> effectStates;   // 0x38

    // RVA: 0x1747E80
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        ScriptPlayable<EffectBehaviour> playable = ScriptPlayable<EffectBehaviour>.Create(graph, 0);
        SetContext(playable.GetBehaviour());
        return playable;
    }

    // RVA: 0x1747F5C
    public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
    {
    }

    // RVA: 0x1747F60
    public EffectClip() : base()
    {
        effectStates = new List<EffectState>();
    }
}
