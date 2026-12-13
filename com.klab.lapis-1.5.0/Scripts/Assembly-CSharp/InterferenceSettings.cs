// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  InterferenceSettings（Glitch 干扰效果参数，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

[Serializable]
public class InterferenceSettings
{
    public float Speed;             // 0x10
    public float Density;           // 0x14
    public float MaxDisplacement;   // 0x18

    // RVA: 0x1762D88
    public InterferenceSettings()
    {
        Speed = 10f;
        Density = 8f;
        MaxDisplacement = 2f;
    }
}
