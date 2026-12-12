// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTimelineRtpcTrack（Wwise Timeline RTPC 轨道，新版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

// dump 中另有 [TrackColor]/[TrackClipType]/[TrackBindingType]，参数不在元数据中，未还原。
public class AkTimelineRtpcTrack : TrackAsset
{
    // RVA: 0x1CBA6CC (Slot: 24)
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)
    {
        Playable playable = ScriptPlayable<AkTimelineRtpcPlayableBehaviour>.Create(
            graph, inputCount);   // 0x1CBA750

        foreach (TimelineClip clip in GetClips())   // 0x1CBA764
        {
            AkTimelineRtpcPlayable rtpcPlayable = (AkTimelineRtpcPlayable)clip.asset;   // 0x1CBA860
            rtpcPlayable.owningClip = clip;                                            // 0x1CBA894
        }

        return playable;   // 0x1CBA9B0
    }

    // RVA: 0x1CBAA00
    public void OnValidate()
    {
        foreach (TimelineClip clip in GetClips())   // 0x1CBAA40
        {
            // SetupClipDisplay 在 AkTimelineRtpcPlayable 中为空方法（0x1CBA39C），
            // 因此汇编中类型检查后无可见副作用。
            AkTimelineRtpcPlayable rtpcPlayable = (AkTimelineRtpcPlayable)clip.asset;   // 0x1CBAB9C
            rtpcPlayable.SetupClipDisplay();                                            // 0x1CBA39C
        }
    }

    // RVA: 0x1CBACA0
    public AkTimelineRtpcTrack()
    {
    }
}
