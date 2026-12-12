// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FaceExpAtt（表情名称标记属性，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

public class FaceExpAtt : Attribute
{
    public string name;   // 0x10

    // RVA: 0x1754700
    public FaceExpAtt(string n)
    {
        name = n;   // 0x175471C
    }
}
