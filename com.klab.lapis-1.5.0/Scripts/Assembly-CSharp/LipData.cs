// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LipData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

[System.Serializable] public class LipData : ScriptableObject
{
    [UnityEngine.SerializeField] public List<DialogLipsync> dialogLip;

    // RVA: 0x1337C64
    public LipData()
    {
        dialogLip = new List<DialogLipsync>();
    }
}
