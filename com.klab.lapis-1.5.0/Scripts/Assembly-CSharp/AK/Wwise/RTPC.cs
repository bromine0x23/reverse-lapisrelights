// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.RTPC（Wwise Game Parameter 包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public class RTPC : BaseType
    {
        public WwiseRtpcReference WwiseObjectReference;   // 0x20

        // RVA: 0x162A3FC
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x162A404（非 WwiseRtpcReference 时写入 null）
            set { WwiseObjectReference = value as WwiseRtpcReference; }
        }

        // RVA: 0x162A494（返回 13 = WwiseObjectType.GameParameter）
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.GameParameter; }
        }

        // RVA: 0x162A49C
        public void SetValue(GameObject gameObject, float value)
        {
            if (IsValid())   // 0x162A4EC
            {
                AkSoundEngine.SetRTPCValue(Id, value, gameObject);   // 0x162A544
            }
        }

        // RVA: 0x162A55C
        public float GetValue(GameObject gameObject)
        {
            float value = 0f;   // 0x162A5AC

            if (IsValid())   // 0x162A5A8
            {
                // 汇编按 gameObject 是否存在选择查询类型：2=GameObject，1=Global。
                int valueType = (int)(gameObject
                    ? AkQueryRTPCValue.RTPCValue_GameObject
                    : AkQueryRTPCValue.RTPCValue_Global);   // 0x162A5E8

                AkSoundEngine.GetRTPCValue(Id, gameObject, 0u, out value, ref valueType);   // 0x162A638
            }

            return value;
        }

        // RVA: 0x162A650
        public void SetGlobalValue(float value)
        {
            if (IsValid())   // 0x162A698
            {
                AkSoundEngine.SetRTPCValue(Id, value);   // 0x162A6E8
            }
        }

        // RVA: 0x162A6FC
        public float GetGlobalValue()
        {
            return GetValue(null);
        }

        // RVA: 0x162A704
        public RTPC()
        {
        }
    }
}
