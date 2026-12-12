// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MaterialState（材质状态，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MaterialState
{
    public string StateName;        // 0x10
    public Material[] materials;    // 0x18
    public List<MaterialClip> Clips; // 0x20
    public float Duration;          // 0x28
    public AnimationCurve Curve;    // 0x30

    // RVA: 0x1F88694
    public MaterialState()
    {
        Clips = new List<MaterialClip>();                        // 0x1F88700
        Curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);          // 0x1F88704
    }
}
