// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  WwiseBankReference（Wwise SoundBank 对象引用，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

public class WwiseBankReference : WwiseObjectReference
{
    // RVA: 0x2C77250（返回 7 = WwiseObjectType.Soundbank）
    public override WwiseObjectType WwiseObjectType
    {
        get { return WwiseObjectType.Soundbank; }
    }

    // RVA: 0x2C77258
    public WwiseBankReference()
    {
    }
}
