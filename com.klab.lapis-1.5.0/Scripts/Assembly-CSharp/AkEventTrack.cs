// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEventTrack（Wwise Timeline 事件轨道，旧版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

// dump 中另有 [TrackColor]/[TrackClipType]/[TrackBindingType]，参数不在元数据中，未还原。
[Obsolete]
public class AkEventTrack : TrackAsset
{
    // RVA: 0x1FD77F0 (Slot: 24)
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        ScriptPlayable<AkEventPlayableBehavior> playable =
            ScriptPlayable<AkEventPlayableBehavior>.Create(graph);   // 0x1FD7874
        playable.SetInputCount(inputCount);                          // 0x1FD7890

        foreach (TimelineClip clip in GetClips())   // 0x1FD789C
        {
            AkEventPlayable eventPlayable = (AkEventPlayable)clip.asset;   // 0x1FD7998
            eventPlayable.owningClip = clip;                               // 0x1FD79E8
        }

        return playable;   // 0x1FD7B04
    }

    // RVA: 0x1FD7B54
    public AkEventTrack()
    {
    }
}
