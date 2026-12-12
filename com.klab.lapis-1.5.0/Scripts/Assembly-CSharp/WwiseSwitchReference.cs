// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  WwiseSwitchReference（Wwise Switch 对象引用，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

public class WwiseSwitchReference : WwiseGroupValueObjectReference
{
    [SerializeField] private WwiseSwitchGroupReference WwiseSwitchGroupReference;   // 0x30

    // RVA: 0x2C774B0（返回 10 = WwiseObjectType.Switch）
    public override WwiseObjectType WwiseObjectType
    {
        get { return WwiseObjectType.Switch; }
    }

    // RVA: 0x2C774B8
    public override WwiseObjectReference GroupObjectReference
    {
        get { return WwiseSwitchGroupReference; }
        // RVA: 0x2C774C0（非 WwiseSwitchGroupReference 时写入 null）
        set { WwiseSwitchGroupReference = value as WwiseSwitchGroupReference; }
    }

    // RVA: 0x2C77550（返回 11 = WwiseObjectType.SwitchGroup）
    public override WwiseObjectType GroupWwiseObjectType
    {
        get { return WwiseObjectType.SwitchGroup; }
    }

    // RVA: 0x2C77558
    public WwiseSwitchReference()
    {
    }
}
