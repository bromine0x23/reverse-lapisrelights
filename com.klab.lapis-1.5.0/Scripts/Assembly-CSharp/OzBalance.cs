// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  OzBalance（小游戏数值配置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

[Serializable]
public class OzBalance
{
    private int balanceid;         // 0x10
    private string balancename;    // 0x18
    private int balancenum;        // 0x20

    // RVA: 0x13EB9C4
    public OzBalance()
    {
        // 0x13EBA0C：字符串字面量 StringLiteral_73（stringliteral.json 索引 72）为空串。
        balancename = "";
    }
}
