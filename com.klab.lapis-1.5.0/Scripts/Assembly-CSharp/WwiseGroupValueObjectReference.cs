// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  WwiseGroupValueObjectReference（Wwise 组-值对象引用基类，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;

public abstract class WwiseGroupValueObjectReference : WwiseObjectReference
{
    public abstract WwiseObjectReference GroupObjectReference { get; set; }
    public abstract WwiseObjectType GroupWwiseObjectType { get; }

    // RVA: 0x2C77268
    public override string DisplayName
    {
        get
        {
            WwiseObjectReference group = GroupObjectReference;   // 0x2C772A4

            // 汇编以 UnityEngine.Object.op_Implicit 判定组引用是否存在（0x2C772DC）。
            if (group)
            {
                return group.ObjectName + " / " + ObjectName;    // 0x2C77308
            }

            return ObjectName;
        }
    }

    // RVA: 0x2C77320
    protected WwiseGroupValueObjectReference()
    {
    }
}
