// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkBank（Wwise SoundBank 加载组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Wwise/AkBank")]
public class AkBank : AkTriggerHandler
{
    public AK.Wwise.Bank data;                    // 0x30
    public bool decodeBank;                       // 0x38
    public bool loadAsynchronous;                 // 0x39
    public bool saveDecodedBank;                  // 0x3A
    public List<int> unloadTriggerList;           // 0x40
    [SerializeField] private string bankNameInternal;    // 0x48
    [SerializeField] private byte[] valueGuidInternal;   // 0x50

    // RVA: 0x1FC6310
    protected override void Awake()
    {
        base.Awake();   // 0x1FC6350
        RegisterTriggers(unloadTriggerList,
            new AkTriggerBase.Trigger(UnloadBank));   // 0x1FC63A0
    }

    // RVA: 0x1FC63A4
    protected override void Start()
    {
        base.Start();   // 0x1FC63E0

        // 汇编比较的常量是 START_TRIGGER_ID（0x4C66E1F7），按反汇编还原。
        if (unloadTriggerList.Contains(START_TRIGGER_ID))   // 0x1FC6400
        {
            data.Unload();   // 0x1FC641C
        }
    }

    // RVA: 0x1FC644C
    public override void HandleEvent(GameObject in_gameObject)
    {
        if (loadAsynchronous)   // 0x1FC6458
        {
            data.LoadAsync(null);   // 0x1FC6474
        }
        else
        {
            data.Load(decodeBank, saveDecodedBank);   // 0x1FC648C
        }
    }

    // RVA: 0x1FC6430
    public void UnloadBank(GameObject in_gameObject)
    {
        data.Unload();   // 0x1FC643C
    }

    // RVA: 0x1FC6494
    protected override void OnDestroy()
    {
        base.OnDestroy();   // 0x1FC64D4
        UnregisterTriggers(unloadTriggerList,
            new AkTriggerBase.Trigger(UnloadBank));   // 0x1FC6524
    }

    [Obsolete]
    // RVA: 0x1FC6528
    public string bankName
    {
        get
        {
            return data == null ? string.Empty : data.Name;   // 0x1FC6574 / 0x1FC6594
        }
    }

    [Obsolete]
    // RVA: 0x1FC6598
    public byte[] valueGuid
    {
        get
        {
            if (data == null)   // 0x1FC65D8
            {
                return null;
            }

            return data.ObjectReference.Guid.ToByteArray();   // 0x1FC6644
        }
    }

    // RVA: 0x1FC665C
    public AkBank()
    {
        data = new AK.Wwise.Bank();   // 0x1FC66A8

        unloadTriggerList = new List<int>();                       // 0x1FC66D0
        unloadTriggerList.Add(DESTROY_TRIGGER_ID);                 // 0x1FC66F0（0xEAA08C95）
    }
}
