// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpringColliderData（弹簧骨骼碰撞体数据，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

public struct SpringColliderData
{
    public float Radius;          // 0x0
    public Vector3 Offset;        // 0x4
    public int SiblingIndex;      // 0x10
    public float SiblingRadius;   // 0x14
    public uint CompareBit;       // 0x18

    // RVA: 0x1D6ED1C
    public float GetRadius(float ratio = 0)
    {
        if (ratio == 0f                       // 0x1D6ED5C
            || SiblingIndex < 0               // 0x1D6ED68
            || Radius == SiblingRadius)       // 0x1D6ED74
        {
            return Radius;                    // 0x1D6ED7C
        }

        // 0x1D6EDBC Mathf.Clamp01(ratio)
        return Radius + (SiblingRadius - Radius) * Mathf.Clamp01(ratio);
    }
}
