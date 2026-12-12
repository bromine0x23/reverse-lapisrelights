// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  WwiseStateReference（Wwise State 对象引用，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

public class WwiseStateReference : WwiseGroupValueObjectReference
{
    [SerializeField] private WwiseStateGroupReference WwiseStateGroupReference;   // 0x30

    // RVA: 0x2C773F8（返回 8 = WwiseObjectType.State）
    public override WwiseObjectType WwiseObjectType
    {
        get { return WwiseObjectType.State; }
    }

    // RVA: 0x2C77400
    public override WwiseObjectReference GroupObjectReference
    {
        get { return WwiseStateGroupReference; }
        // RVA: 0x2C77408（非 WwiseStateGroupReference 时写入 null）
        set { WwiseStateGroupReference = value as WwiseStateGroupReference; }
    }

    // RVA: 0x2C77498（返回 9 = WwiseObjectType.StateGroup）
    public override WwiseObjectType GroupWwiseObjectType
    {
        get { return WwiseObjectType.StateGroup; }
    }

    // RVA: 0x2C774A0
    public WwiseStateReference()
    {
    }
}
