// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkRTPCPlayableBehaviour（Wwise Timeline RTPC 播放行为，旧版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;

[Obsolete]
[Serializable]
public class AkRTPCPlayableBehaviour : PlayableBehaviour
{
    [SerializeField] private float RTPCValue;   // 0x10
    // 以下为自动属性；dump 中访问器为“public set / private get”，
    // 因此属性本身声明为 public、getter 显式限制为 private。
    public bool setRTPCGlobally { private get; set; }        // 0x14
    public bool overrideTrackObject { private get; set; }    // 0x15
    public GameObject rtpcObject { private get; set; }       // 0x18
    public AK.Wwise.RTPC parameter { private get; set; }     // 0x20

    // RVA: 0x159AC6C / 0x159AC78（自动属性访问器）
    // RVA: 0x159AC80 / 0x159AC8C
    // RVA: 0x159AC94 / 0x159AC9C
    // RVA: 0x159ACA4 / 0x159ACAC

    // RVA: 0x159ACB4 (Slot: 20)
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (parameter != null)   // 0x159AD04
        {
            if (!overrideTrackObject)   // 0x159AD0C
            {
                GameObject go = playerData as GameObject;   // 0x159AD14–0x159AD30
                if (go != null)                             // 0x159AD64
                {
                    rtpcObject = go;                        // 0x159AD6C
                }
            }

            if (setRTPCGlobally || rtpcObject == null)   // 0x159AD70 / 0x159ADAC
            {
                parameter.SetGlobalValue(RTPCValue);      // 0x159ADC0
            }
            else
            {
                parameter.SetValue(rtpcObject, RTPCValue);   // 0x159AE1C
            }
        }

        base.ProcessFrame(playable, info, playerData);   // 0x159ADEC
    }

    // RVA: 0x159AC64
    public AkRTPCPlayableBehaviour()
    {
    }
}
