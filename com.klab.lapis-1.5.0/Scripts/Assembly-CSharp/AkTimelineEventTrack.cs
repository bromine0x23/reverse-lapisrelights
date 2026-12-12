// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTimelineEventTrack（Wwise Timeline 事件轨道，新版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

// dump 中另有 [TrackColor]/[TrackClipType]/[TrackBindingType]，参数不在元数据中，未还原。
public class AkTimelineEventTrack : TrackAsset
{
    // RVA: 0x1CB9FD0 (Slot: 24)
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        ScriptPlayable<AkTimelineEventPlayableBehavior> playable =
            ScriptPlayable<AkTimelineEventPlayableBehavior>.Create(graph);   // 0x1CBA054
        playable.SetInputCount(inputCount);                                  // 0x1CBA070

        foreach (TimelineClip clip in GetClips())   // 0x1CBA07C
        {
            AkTimelineEventPlayable eventPlayable = (AkTimelineEventPlayable)clip.asset;   // 0x1CBA178
            eventPlayable.owningClip = clip;                                               // 0x1CBA1C8
        }

        return playable;   // 0x1CBA2E4
    }

    // RVA: 0x1CBA334
    public AkTimelineEventTrack()
    {
    }
}
