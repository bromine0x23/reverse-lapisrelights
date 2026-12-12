// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MatFrame（材质关键帧，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class MatFrame
{
    public string propertyName;   // 0x10
    public PropertyType type;     // 0x18
    public Color color;           // 0x1C
    public float value;           // 0x2C
    public Vector4 vector;        // 0x30
    public string key;            // 0x40
    public float weight;          // 0x48

    // RVA: 0x1F85468
    public MatFrame()
    {
        color = Color.white;   // 0x1F8547C
    }
}
