// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Switch.Case（分支场景配置）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;

public partial class Switch
{
    [Serializable]
    public class Case
    {
        public string CaseKey;                 // 0x10
        public SceneReference timeline;        // 0x18
        [HideInInspector] public PlayableDirector _timeline;   // 0x20
        [HideInInspector] public SwitchBehaviour behaviour;    // 0x28
        public string GotoDialogID;            // 0x30
        public bool Selected;                  // 0x38
        public string PrizeId;                 // 0x40

        // RVA: 0x1ACCF90
        public Case Clone()
        {
            return MemberwiseClone() as Case;   // 0x1ACCFCC
        }

        // RVA: 0x1ACD09C
        public Case()
        {
        }
    }
}
