// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  VowelData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System.Collections.Generic;

[System.Serializable]
public class VowelData
{
    public List<VowelBlendData> BlendData { get => blendData; set => blendData = value; }
    [UnityEngine.SerializeField] private Vowel vowel; // 0x10
    [UnityEngine.SerializeField] private List<VowelBlendData> blendData; // 0x18

    public Vowel Vowel { get => vowel; set => vowel = value; }

    // RVA: 0x2C76DDC
    public VowelData()
    {
    }
}
