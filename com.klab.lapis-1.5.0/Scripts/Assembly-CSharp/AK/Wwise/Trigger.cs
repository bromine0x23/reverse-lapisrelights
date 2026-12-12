// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.Trigger（Wwise Trigger 包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public class Trigger : BaseType
    {
        public WwiseTriggerReference WwiseObjectReference;   // 0x20

        // RVA: 0x162A9D0
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x162A9D8（非 WwiseTriggerReference 时写入 null）
            set { WwiseObjectReference = value as WwiseTriggerReference; }
        }

        // RVA: 0x162AA68（返回 14 = WwiseObjectType.Trigger）
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.Trigger; }
        }

        // RVA: 0x162AA70
        public void Post(GameObject gameObject)
        {
            if (IsValid())   // 0x162AAB8
            {
                AkSoundEngine.PostTrigger(Id, gameObject);   // 0x162AB08
            }
        }

        // RVA: 0x162AB1C
        public Trigger()
        {
        }
    }
}
