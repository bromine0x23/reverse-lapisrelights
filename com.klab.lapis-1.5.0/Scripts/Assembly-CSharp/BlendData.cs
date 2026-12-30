// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BlendData
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

[System.Serializable]
public class BlendData
{
    [UnityEngine.SerializeField] private eFacialParts parts; // 0x10
    [UnityEngine.SerializeField] private string shapeId; // 0x18
    [UnityEngine.SerializeField] private float blendValue; // 0x20

    public eFacialParts Parts { get => parts; set => parts = value; }
    public string ShapeId { get => shapeId; set => shapeId = value; }
    public float BlendValue { get => blendValue; set => blendValue = value; }

    // RVA: 0x19997E8
    public BlendData()
    {
    }
}
