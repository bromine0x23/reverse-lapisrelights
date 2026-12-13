// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PostProcessClip
//  来源：dump_model.json + IDA ARM64（0x153E444 / 0x153E630 / 0x153E638 / 0x153E714）
// =============================================================================

using System;
using TimeLine;
using SeanLib.PostProcessV2;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class PostProcessClip : Clip
{
    public SeanPostProcessSetting State;   // 0x38

    // RVA: 0x153E444
    public void PasteFromDefault()
    {
        SeanPostProcessLayer layer = UnityEngine.Object.FindObjectOfType<SeanPostProcessLayer>();
        if (layer == null)
        {
            return;
        }

        if (layer.volumeMachine.Default == null)
        {
            return;
        }

        State = layer.volumeMachine.Default.setting.Clone();
        State.PostEffectSettings.Clear();

        foreach (PostEffectSetting item in layer.volumeMachine.Default.setting.PostEffectSettings)
        {
            State.PostEffectSettings.Add(item);
        }
    }

    public override ClipCaps clipCaps
    {
        // RVA: 0x153E630
        get { return ClipCaps.Blending; }
    }

    // RVA: 0x153E638
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        ScriptPlayable<PostProcessBehaviour> playable = ScriptPlayable<PostProcessBehaviour>.Create(graph, 0);
        SetContext(playable.GetBehaviour());
        return playable;
    }

    // RVA: 0x153E714
    public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
    {
    }

    // RVA: 0x153E718
    public PostProcessClip() : base() { }
}
