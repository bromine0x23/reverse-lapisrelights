// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TearingSettings（Glitch 撕裂效果参数，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;

[Serializable]
public class TearingSettings
{
    public float Speed;             // 0x10
    public float Intensity;         // 0x14（[Range]，参数不可恢复）
    public float MaxDisplacement;   // 0x18（[Range]）
    public bool AllowFlipping;      // 0x1C
    public bool YuvColorBleeding;   // 0x1D
    public float YuvOffset;         // 0x20（[Range]）

    // RVA: 0x1448268
    public TearingSettings()
    {
    }
}
