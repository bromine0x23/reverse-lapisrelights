// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ExitController / Phone_ExitController
//  来源：dump_model.json + IDA ARM64（0x174F1C0/0x174F280/0x174F340/0x19B75A0）
// =============================================================================

public class ExitController : UIController
{
    // RVA: 0x174F1C0
    public override void RegistEvent()
    {
        base.RegistEvent();
        Kit.Events.OnExit.AddEventListener(Exit);
    }

    // RVA: 0x174F280
    public override void UnRegistEvent()
    {
        base.UnRegistEvent();
        Kit.Events.OnExit.RemoveEventListener(Exit);
    }

    // RVA: 0x174F340
    public virtual void Exit(bool activeExit)
    {
        Kit.Lua.Call(activeExit ? "Exit" : "EndScenario");
    }

    // RVA: 0x174F3C8
    public ExitController() : base() { }
}

public class Phone_ExitController : ExitController
{
    // RVA: 0x19B75A0
    public override void Exit(bool activeExit)
    {
        Kit.Lua.Call<bool>("OnExit", activeExit);
    }

    // RVA: 0x19B7628
    public Phone_ExitController() : base() { }
}
