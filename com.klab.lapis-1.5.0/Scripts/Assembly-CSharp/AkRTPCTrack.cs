// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRTPCTrack（Wwise Timeline RTPC 轨道，旧版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

// dump 中另有 [TrackColor]/[TrackClipType]/[TrackBindingType]，参数不在元数据中，未还原。
[Obsolete]
public class AkRTPCTrack : TrackAsset
{
    public AK.Wwise.RTPC Parameter;   // 0xA0

    // RVA: 0x159AE28 (Slot: 24)
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        Playable playable = ScriptPlayable<AkRTPCPlayableBehaviour>.Create(
            graph, inputCount);        // 0x159AEA8
        setPlayableProperties();       // 0x159AEB8
        return playable;               // 0x159AEE0
    }

    // RVA: 0x159AEE4
    public void setPlayableProperties()
    {
        foreach (TimelineClip clip in GetClips())   // 0x159AF28
        {
            AkRTPCPlayable rTPCPlayable = (AkRTPCPlayable)clip.asset;   // 0x159B024
            rTPCPlayable.Parameter = Parameter;                         // 0x159B058
            rTPCPlayable.OwningClip = clip;                             // 0x159B05C
        }
    }

    // RVA: 0x159B1A4
    public void OnValidate()
    {
        foreach (TimelineClip clip in GetClips())   // 0x159B1E8
        {
            AkRTPCPlayable rTPCPlayable = (AkRTPCPlayable)clip.asset;   // 0x159B2E4
            rTPCPlayable.Parameter = Parameter;                         // 0x159B318
        }
    }

    // RVA: 0x159B45C
    public AkRTPCTrack()
    {
    }
}
