// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEventPlayable（Wwise Timeline 事件片段，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Obsolete]
public class AkEventPlayable : PlayableAsset, ITimelineClipAsset
{
    public AK.Wwise.Event akEvent;                        // 0x18
    [SerializeField] private AkCurveInterpolation blendInCurve;   // 0x20
    [SerializeField] private AkCurveInterpolation blendOutCurve;  // 0x24
    [SerializeField] private ExposedReference<GameObject> emitterObjectRef;   // 0x28
    public float eventDurationMax;                        // 0x38
    public float eventDurationMin;                        // 0x3C
    [System.NonSerialized] public TimelineClip owningClip;                       // 0x40
    [SerializeField] private bool retriggerEvent;         // 0x48
    public bool UseWwiseEventDuration;                    // 0x49
    [SerializeField] private bool StopEventAtClipEnd;     // 0x4A

    // RVA: 0x1FD6724 (Slot: 9)
    ClipCaps ITimelineClipAsset.clipCaps
    {
        get { return ClipCaps.Looping | ClipCaps.Blending; }   // 0x1FD6724（返回 0x11）
    }

    // RVA: 0x1FD672C (Slot: 6)
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        ScriptPlayable<AkEventPlayableBehavior> playable =
            ScriptPlayable<AkEventPlayableBehavior>.Create(graph);   // 0x1FD67B8

        GameObject eventObject = emitterObjectRef.Resolve(graph.GetResolver());   // 0x1FD67E4
        if (eventObject == null)   // 0x1FD681C
        {
            eventObject = owner;
        }

        if (eventObject == null || akEvent == null)   // 0x1FD6850 / 0x1FD685C
        {
            return playable;
        }

        AkEventPlayableBehavior behaviour = playable.GetBehaviour();   // 0x1FD6870

        behaviour.akEvent = akEvent;                 // 0x1FD6880
        behaviour.blendInCurve = blendInCurve;       // 0x1FD6884
        behaviour.blendOutCurve = blendOutCurve;     // 0x1FD688C

        if (owningClip != null)   // 0x1FD6894
        {
            behaviour.easeInDuration = (float)owningClip.easeInDuration;      // 0x1FD68A0
            behaviour.easeOutDuration = (float)owningClip.easeOutDuration;    // 0x1FD68B8
            behaviour.blendInDuration = (float)owningClip.blendInDuration;    // 0x1FD68D0
            behaviour.blendOutDuration = (float)owningClip.blendOutDuration;  // 0x1FD68E8
        }
        else
        {
            behaviour.blendInDuration = 0f;    // 0x1FD68F8（stp xzr,xzr）
            behaviour.blendOutDuration = 0f;
        }

        behaviour.retriggerEvent = retriggerEvent;              // 0x1FD68FC
        behaviour.eventObject = eventObject;                    // 0x1FD6908
        behaviour.StopEventAtClipEnd = StopEventAtClipEnd;      // 0x1FD6904
        behaviour.overrideTrackEmitterObject = eventObject != null;   // 0x1FD6934
        behaviour.eventDurationMin = eventDurationMin;          // 0x1FD6940
        behaviour.eventDurationMax = eventDurationMax;          // 0x1FD6948

        return playable;   // 0x1FD6980
    }

    // RVA: 0x1FD69A0
    public AkEventPlayable()
    {
        akEvent = new AK.Wwise.Event();                     // 0x1FD69EC
        blendInCurve = AkCurveInterpolation.AkCurveInterpolation_Linear;    // 0x1FD69F0（写入 4）
        blendOutCurve = AkCurveInterpolation.AkCurveInterpolation_Linear;
        eventDurationMax = -1f;                             // 0x1FD69F4
        eventDurationMin = -1f;
        UseWwiseEventDuration = true;                       // 0x1FD69F8（0x0101 写入 0x49/0x4A）
        StopEventAtClipEnd = true;
    }
}
