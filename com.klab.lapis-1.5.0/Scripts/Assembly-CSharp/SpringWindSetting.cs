// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpringWindSetting（弹簧骨骼风力配置，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

// dump 中另有 [CreateAssetMenu]，参数不在元数据中，未还原。
[Serializable]
public class SpringWindSetting : ScriptableObject
{
    public Vector3 direction;       // 0x18
    public float power;             // 0x24
    public float disorderFrequent;  // 0x28

    // RVA: 0x1D70604
    public SpringWindSetting()
    {
    }
}
