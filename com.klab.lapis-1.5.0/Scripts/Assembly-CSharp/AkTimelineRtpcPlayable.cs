// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTimelineRtpcPlayable（Wwise Timeline RTPC 片段）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class AkTimelineRtpcPlayable : PlayableAsset, ITimelineClipAsset
{
    public AK.Wwise.RTPC RTPC;                    // 0x18
    public bool setGlobally;                      // 0x20
    public AkTimelineRtpcPlayableBehaviour template;   // 0x28

    // RVA: 0x1CBA39C
    public void SetupClipDisplay()
    {
    }

    // RVA: 0x1CBA3A0 / 0x1CBA3A8（自动属性访问器）
    public TimelineClip owningClip { get; set; }       // 0x30

    // RVA: 0x1CBA3B0 (Slot: 9)
    ClipCaps ITimelineClipAsset.clipCaps
    {
        get { return ClipCaps.None; }   // 0x1CBA3B0（返回 0）
    }

    // RVA: 0x1CBA3B8 (Slot: 6)
    public override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject)
    {
        ScriptPlayable<AkTimelineRtpcPlayableBehaviour> playable =
            ScriptPlayable<AkTimelineRtpcPlayableBehaviour>.Create(graph, template, 0);   // 0x1CBA448

        AkTimelineRtpcPlayableBehaviour behaviour = playable.GetBehaviour();   // 0x1CBA464

        behaviour.RTPC = RTPC;                     // 0x1CBA46C / 0x1CBA474
        behaviour.setGlobally = setGlobally;       // 0x1CBA478 / 0x1CBA484
        behaviour.gameObject = gameObject;         // 0x1CBA480

        return playable;   // 0x1CBA490
    }

    // RVA: 0x1CBA4B0
    public AkTimelineRtpcPlayable()
    {
        RTPC = new AK.Wwise.RTPC();                                          // 0x1CBA4FC
        template = new AkTimelineRtpcPlayableBehaviour();                    // 0x1CBA51C
    }
}
