// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FacialData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections.Generic;

[Serializable]
public class FacialData
{
    [UnityEngine.SerializeField] private eFaceExpression expression; // 0x10
    [UnityEngine.SerializeField] private bool blink; // 0x14
    [UnityEngine.SerializeField] private List<BlendData> blendData; // 0x18
    [UnityEngine.SerializeField] private float cheekPower; // 0x20
    [UnityEngine.SerializeField] private float foreheadShade; // 0x24
    [UnityEngine.SerializeField] private float eyeHighlight; // 0x28
    [UnityEngine.SerializeField] private float eyeScale; // 0x2C

    public eFaceExpression Expression { get => expression; set => expression = value; }
    public bool Blink { get => blink; set => blink = value; }
    public List<BlendData> BlendData { get => blendData; set => blendData = value; }
    public float CheekPower { get => cheekPower; set => cheekPower = value; }
    public float ForeheadShade { get => foreheadShade; set => foreheadShade = value; }
    public float EyeHighlight { get => eyeHighlight; set => eyeHighlight = value; }
    public float EyeScale { get => eyeScale; set => eyeScale = value; }

    // RVA: 0x17547A0
    public FacialData()
    {
    }
}
