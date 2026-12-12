// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.State（Wwise State 值包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public class State : BaseGroupType
    {
        public WwiseStateReference WwiseObjectReference;   // 0x30

        // RVA: 0x162A70C
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x162A714（非 WwiseStateReference 时写入 null）
            set { WwiseObjectReference = value as WwiseStateReference; }
        }

        // RVA: 0x162A7A4（返回 8 = WwiseObjectType.State）
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.State; }
        }

        // RVA: 0x162A7AC（返回 9 = WwiseObjectType.StateGroup）
        public override WwiseObjectType WwiseObjectGroupType
        {
            get { return WwiseObjectType.StateGroup; }
        }

        // RVA: 0x162A7B4
        public void SetValue()
        {
            if (IsValid())   // 0x162A7F4
            {
                AkSoundEngine.SetState(GroupId, Id);   // 0x162A84C
            }
        }

        // RVA: 0x162A85C
        public State()
        {
        }
    }
}
