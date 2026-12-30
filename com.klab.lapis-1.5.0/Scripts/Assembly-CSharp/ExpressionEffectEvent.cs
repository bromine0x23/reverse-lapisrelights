// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ExpressionEffectEvent
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

[System.Serializable]
public class ExpressionEffectEvent
{
    [UnityEngine.SerializeField] private float m_Time; // 0x10
    [UnityEngine.SerializeField] private string m_EffectName; // 0x18

    public float Time => m_Time;
    public string EffectName => m_EffectName;


    // RVA: 0x174F3E8
    public ExpressionEffectEvent()
    {
        m_EffectName = string.Empty;
    }
}
