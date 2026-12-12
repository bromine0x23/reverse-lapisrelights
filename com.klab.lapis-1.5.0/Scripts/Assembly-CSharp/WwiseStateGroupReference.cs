// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  WwiseStateGroupReference（Wwise StateGroup 对象引用，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

public class WwiseStateGroupReference : WwiseObjectReference
{
    // RVA: 0x2C773EC（返回 9 = WwiseObjectType.StateGroup）
    public override WwiseObjectType WwiseObjectType
    {
        get { return WwiseObjectType.StateGroup; }
    }

    // RVA: 0x2C773F4
    public WwiseStateGroupReference()
    {
    }
}
