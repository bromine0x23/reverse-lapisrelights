// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTimelineEventPlayable（Wwise Timeline 事件片段，新版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class AkTimelineEventPlayable : PlayableAsset, ITimelineClipAsset
{
    public AK.Wwise.Event akEvent;                        // 0x18
    [SerializeField] private AkCurveInterpolation blendInCurve;   // 0x20
    [SerializeField] private AkCurveInterpolation blendOutCurve;  // 0x24
    public float eventDurationMax;                        // 0x28
    public float eventDurationMin;                        // 0x2C
    [System.NonSerialized] public TimelineClip owningClip;                       // 0x30
    [SerializeField] private bool retriggerEvent;         // 0x38
    public bool UseWwiseEventDuration;                    // 0x39
    [SerializeField] private bool StopEventAtClipEnd;     // 0x3A

    // RVA: 0x1CB8FA4 (Slot: 9)
    ClipCaps ITimelineClipAsset.clipCaps
    {
        get { return ClipCaps.Looping | ClipCaps.Blending; }   // 0x1CB8FA4（返回 0x11）
    }

    // RVA: 0x1CB8FAC (Slot: 6)
    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        ScriptPlayable<AkTimelineEventPlayableBehavior> playable =
            ScriptPlayable<AkTimelineEventPlayableBehavior>.Create(graph);   // 0x1CB9034

        if (akEvent == null)   // 0x1CB903C
        {
            return playable;
        }

        AkTimelineEventPlayableBehavior behaviour = playable.GetBehaviour();   // 0x1CB9054

        behaviour.akEvent = akEvent;                 // 0x1CB9064
        behaviour.blendInCurve = blendInCurve;       // 0x1CB9068
        behaviour.blendOutCurve = blendOutCurve;     // 0x1CB9070

        if (owningClip != null)   // 0x1CB9078
        {
            behaviour.easeInDuration = (float)owningClip.easeInDuration;      // 0x1CB9084
            behaviour.easeOutDuration = (float)owningClip.easeOutDuration;    // 0x1CB909C
            behaviour.blendInDuration = (float)owningClip.blendInDuration;    // 0x1CB90B4
            behaviour.blendOutDuration = (float)owningClip.blendOutDuration;  // 0x1CB90CC
        }
        else
        {
            behaviour.blendInDuration = 0f;    // 0x1CB9110（stp xzr,xzr）
            behaviour.blendOutDuration = 0f;
        }

        behaviour.retriggerEvent = retriggerEvent;              // 0x1CB9114
        behaviour.eventObject = owner;                          // 0x1CB9120
        behaviour.StopEventAtClipEnd = StopEventAtClipEnd;      // 0x1CB911C
        behaviour.eventDurationMin = eventDurationMin;          // 0x1CB9128
        behaviour.eventDurationMax = eventDurationMax;          // 0x1CB9130

        return playable;   // 0x1CB9168
    }

    // RVA: 0x1CB9188
    public AkTimelineEventPlayable()
    {
        akEvent = new AK.Wwise.Event();                     // 0x1CB91D4
        blendInCurve = AkCurveInterpolation.AkCurveInterpolation_Linear;    // 0x1CB91D8（写入 4）
        blendOutCurve = AkCurveInterpolation.AkCurveInterpolation_Linear;
        eventDurationMax = -1f;                             // 0x1CB91DC
        eventDurationMin = -1f;
        UseWwiseEventDuration = true;                       // 0x1CB91E0（0x0101 写入 0x39/0x3A）
        StopEventAtClipEnd = true;
    }
}
