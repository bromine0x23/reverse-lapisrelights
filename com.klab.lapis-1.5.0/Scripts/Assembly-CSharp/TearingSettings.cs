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
    [UnityEngine.Range(0f, 1f)]
    public float Intensity;         // 0x14
    [UnityEngine.Range(0f, 0.5f)]
    public float MaxDisplacement;   // 0x18
    public bool AllowFlipping;      // 0x1C
    public bool YuvColorBleeding;   // 0x1D
    [UnityEngine.Range(-2f, 2f)]
    public float YuvOffset;         // 0x20

    // RVA: 0x1448268
    public TearingSettings()
    {
        Speed = 1f;
        Intensity = 0.25f;
        MaxDisplacement = 0.05f;
        YuvColorBleeding = true;
        YuvOffset = 0.5f;
    }
}
