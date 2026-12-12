// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.Switch（Wwise Switch 值包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public class Switch : BaseGroupType
    {
        public WwiseSwitchReference WwiseObjectReference;   // 0x30

        // RVA: 0x162A864
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x162A86C（非 WwiseSwitchReference 时写入 null）
            set { WwiseObjectReference = value as WwiseSwitchReference; }
        }

        // RVA: 0x162A8FC（返回 10 = WwiseObjectType.Switch）
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.Switch; }
        }

        // RVA: 0x162A904（返回 11 = WwiseObjectType.SwitchGroup）
        public override WwiseObjectType WwiseObjectGroupType
        {
            get { return WwiseObjectType.SwitchGroup; }
        }

        // RVA: 0x162A90C
        public void SetValue(GameObject gameObject)
        {
            if (IsValid())   // 0x162A954
            {
                AkSoundEngine.SetSwitch(GroupId, Id, gameObject);   // 0x162A9B4
            }
        }

        // RVA: 0x162A9C8
        public Switch()
        {
        }
    }
}
