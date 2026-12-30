// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ExpressionEvent
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
//  构造中：Expression = eFaceExpression.USUALLY，TransitionDuration = 0.1f。
// =============================================================================

[System.Serializable]
public class ExpressionEvent
{
    [UnityEngine.SerializeField] private float m_Time; // 0x10
    [UnityEngine.SerializeField] private eFaceExpression m_Expression; // 0x14
    [UnityEngine.SerializeField] private bool m_MouthOpen; // 0x18
    [UnityEngine.SerializeField] private float m_TransitionDuration; // 0x1C

    public float Time => m_Time;
    public eFaceExpression Expression => m_Expression;
    public bool MouthOpen => m_MouthOpen;
    public float TransitionDuration => m_TransitionDuration;


    // RVA: 0x174F478
    public ExpressionEvent()
    {
        m_Expression = eFaceExpression.USUALLY;
        m_TransitionDuration = 0.1f;
    }
}
