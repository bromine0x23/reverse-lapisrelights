// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRTPCPlayable（Wwise Timeline RTPC 片段，旧版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Obsolete]
[Serializable]
public class AkRTPCPlayable : PlayableAsset, ITimelineClipAsset
{
    public bool overrideTrackObject;                       // 0x18
    public ExposedReference<GameObject> RTPCObject;        // 0x20
    public bool setRTPCGlobally;                           // 0x30
    public AkRTPCPlayableBehaviour template;               // 0x38
    public AK.Wwise.RTPC Parameter { get; set; }           // 0x40（自动属性）
    public TimelineClip OwningClip { get; set; }           // 0x48（自动属性）

    // RVA: 0x159AA98 (Slot: 9)
    ClipCaps ITimelineClipAsset.clipCaps
    {
        get { return ClipCaps.None; }   // 0x159AA98（返回 0）
    }

    // RVA: 0x159AAA0 (Slot: 6)
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        ScriptPlayable<AkRTPCPlayableBehaviour> playable =
            ScriptPlayable<AkRTPCPlayableBehaviour>.Create(graph, template, 0);   // 0x159AB34

        AkRTPCPlayableBehaviour behaviour = playable.GetBehaviour();   // 0x159AB50

        behaviour.overrideTrackObject = overrideTrackObject;   // 0x159AB58 / 0x159AB60
        behaviour.setRTPCGlobally = setRTPCGlobally;           // 0x159AB64 / 0x159AB68

        GameObject rtpcObject = go;   // 0x159AAC0（x20 = go）
        if (overrideTrackObject)      // 0x159AB6C
        {
            rtpcObject = RTPCObject.Resolve(graph.GetResolver());   // 0x159AB98
        }

        behaviour.rtpcObject = rtpcObject;   // 0x159ABA0
        behaviour.parameter = Parameter;     // 0x159ABA4

        return playable;   // 0x159ABDC
    }

    // RVA: 0x159ABFC
    public AkRTPCPlayable()
    {
        template = new AkRTPCPlayableBehaviour();   // 0x159AC48
    }
}
