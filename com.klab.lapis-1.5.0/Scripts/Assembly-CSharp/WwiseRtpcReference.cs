// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  WwiseRtpcReference（Wwise GameParameter 对象引用，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

public class WwiseRtpcReference : WwiseObjectReference
{
    // RVA: 0x2C773E0（返回 13 = WwiseObjectType.GameParameter）
    public override WwiseObjectType WwiseObjectType
    {
        get { return WwiseObjectType.GameParameter; }
    }

    // RVA: 0x2C773E8
    public WwiseRtpcReference()
    {
    }
}
