// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ActorStateMixer
//  来源：dump_model.json + IDA ARM64（0x163BB4C）
// =============================================================================

using UnityEngine;

public class ActorStateMixer : TimeLine.Mixer
{
    [System.NonSerialized] public AnimatorOverrideController overrider;   // 0x30

    // RVA: 0x163BB4C
    public ActorStateMixer() : base() { }
}
