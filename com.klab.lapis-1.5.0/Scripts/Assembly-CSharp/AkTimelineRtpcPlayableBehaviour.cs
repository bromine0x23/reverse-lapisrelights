// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTimelineRtpcPlayableBehaviour（Wwise Timeline RTPC 播放行为）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class AkTimelineRtpcPlayableBehaviour : PlayableBehaviour
{
    [SerializeField] private float value;   // 0x10
    public AK.Wwise.RTPC RTPC { get; set; }          // 0x18（自动属性，RVA 0x1CBA540/0x1CBA548）
    public bool setGlobally { get; set; }            // 0x20（自动属性，RVA 0x1CBA550/0x1CBA55C）
    public GameObject gameObject { get; set; }       // 0x28（自动属性，RVA 0x1CBA564/0x1CBA56C）

    // RVA: 0x1CBA574 (Slot: 20)
    public override void ProcessFrame(Playable playable, FrameData frameData, object playerData)
    {
        base.ProcessFrame(playable, frameData, playerData);   // 0x1CBA5EC

        if (RTPC == null)   // 0x1CBA5F0
        {
            return;
        }

        GameObject go = playerData as GameObject;   // 0x1CBA5F8–0x1CBA610
        if (go != null)                             // 0x1CBA640
        {
            gameObject = go;                        // 0x1CBA648
        }

        if (setGlobally)   // 0x1CBA64C
        {
            RTPC.SetGlobalValue(value);   // 0x1CBA664
        }
        else if (gameObject)   // 0x1CBA66C–0x1CBA694（Object.op_Implicit）
        {
            RTPC.SetValue(gameObject, value);   // 0x1CBA6AC
        }
    }

    // RVA: 0x1CBA538
    public AkTimelineRtpcPlayableBehaviour()
    {
    }
}
