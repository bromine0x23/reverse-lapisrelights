// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AK.Wwise.Bank（Wwise SoundBank 包装）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

namespace AK.Wwise
{
    [Serializable]
    public class Bank : BaseType
    {
        public WwiseBankReference WwiseObjectReference;   // 0x20

        // RVA: 0x162947C
        public override WwiseObjectReference ObjectReference
        {
            get { return WwiseObjectReference; }
            // RVA: 0x1629484（非 WwiseBankReference 时写入 null）
            set { WwiseObjectReference = value as WwiseBankReference; }
        }

        // RVA: 0x1629514（返回 7 = WwiseObjectType.Soundbank）
        public override WwiseObjectType WwiseObjectType
        {
            get { return WwiseObjectType.Soundbank; }
        }

        // RVA: 0x162951C
        public void Load(bool decodeBank = false, bool saveDecodedBank = false)
        {
            if (IsValid())   // 0x1629568
            {
                AkBankManager.LoadBank(Name, decodeBank, saveDecodedBank);   // 0x16295C4
            }
        }

        // RVA: 0x16295D8
        public void LoadAsync(AkCallbackManager.BankCallback callback = null)
        {
            if (IsValid())   // 0x1629620
            {
                AkBankManager.LoadBankAsync(Name, callback);   // 0x1629678
            }
        }

        // RVA: 0x162968C
        public void Unload()
        {
            if (IsValid())   // 0x16296CC
            {
                AkBankManager.UnloadBank(Name);   // 0x162971C
            }
        }

        // RVA: 0x162972C
        public Bank()
        {
        }
    }
}
