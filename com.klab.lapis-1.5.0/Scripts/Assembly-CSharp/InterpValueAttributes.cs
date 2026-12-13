// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  InterpMaxValueAttribute / InterpMinValueAttribute
//  来源：dump_model.json + IDA ARM64（smallbatch8.json）
// =============================================================================

using SeanLib.Core;

public class InterpMaxValueAttribute : InspectorPlus.InspectorPlusAttribute
{
    public float Value { get; private set; }   // 0x14

    // RVA: 0x17631A8
    public InterpMaxValueAttribute(float value) : base()
    {
        Value = value;
    }
}

public class InterpMinValueAttribute : InspectorPlus.InspectorPlusAttribute
{
    public float Value { get; private set; }   // 0x14

    // RVA: 0x17631EC
    public InterpMinValueAttribute(float value) : base()
    {
        Value = value;
    }
}
