// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UIEnding
//  来源：dump_model.json + IDA ARM64（0x172092C）
// =============================================================================

public class UIEnding : UIView
{
    // RVA: 0x172092C
    public void ClickExit()
    {
        Kit.Events.OnExit.Dispatch(true);
    }

    // RVA: 0x17209A0
    public UIEnding() : base() { }
}
