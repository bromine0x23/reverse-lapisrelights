// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ExpressionEventData
//  来源：dump_model.json + IDA ARM64（smalltypes.json）
// =============================================================================

public class ExpressionEventData : AnimationEventData
{
    public eFaceExpression expression;   // 0x18
    public bool mouthOpen;               // 0x1C
    public float transitionDuration;     // 0x20

    // RVA: 0x174F494
    public ExpressionEventData() : base() { }
}
