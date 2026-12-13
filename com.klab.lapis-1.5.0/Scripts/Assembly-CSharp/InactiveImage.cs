// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  InactiveImage
//  来源：dump_model.json + IDA ARM64（smalltypes.json）
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

public class InactiveImage : Image
{
    // RVA: 0x175C180
    public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        return false;
    }

    // RVA: 0x175C188
    public InactiveImage() : base() { }
}
