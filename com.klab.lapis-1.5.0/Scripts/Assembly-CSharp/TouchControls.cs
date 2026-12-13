// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  TouchButton / TouchInputField / TouchToggle
//  来源：dump_model.json + IDA ARM64（smallbatch3.json）
// =============================================================================

using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouchButton : Button
{
    // RVA: 0x14542BC
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging) return;
        base.OnPointerClick(eventData);
    }

    // RVA: 0x14542E0
    public TouchButton() : base() { }
}

public class TouchInputField : InputField
{
    // RVA: 0x14548F0
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging) return;
        base.OnPointerClick(eventData);
    }

    // RVA: 0x1454914
    public TouchInputField() : base() { }
}

public class TouchToggle : Toggle
{
    // RVA: 0x1454F84
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging) return;
        base.OnPointerClick(eventData);
    }

    // RVA: 0x1454FA8
    public TouchToggle() : base() { }
}
