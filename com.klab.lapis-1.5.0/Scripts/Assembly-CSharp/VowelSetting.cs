// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  VowelSetting
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class VowelSetting : ScriptableObject
{
    [SerializeField] private List<VowelData> vowelData; // 0x18

    public List<VowelData> VowelData { get => vowelData; set => vowelData = value; }

    // RVA: 0x2C77108
    public VowelSetting()
    {
    }
}
